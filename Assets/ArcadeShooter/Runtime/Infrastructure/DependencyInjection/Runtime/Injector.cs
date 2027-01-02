using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcadeShooter.Infrastructure.DependencyInjection
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method | AttributeTargets.Property)]
    public sealed class InjectAttribute : PropertyAttribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ProvideAttribute : PropertyAttribute { }

    public interface IDependencyProvider { }


    public class Injector : MonoBehaviour
    {
        public static Injector Instance { get; private set; }

        [SerializeField] private bool _showDebugMessages = false;

        private const BindingFlags k_bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private readonly Dictionary<Type, object> _registry = new();


        public void Initialize()
        {
            if (!Application.isPlaying)
                return;

            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }


        public void RegisterAsDependencyProvider(IDependencyProvider provider)
        {
            if (provider == null)
                throw new ArgumentNullException(nameof(provider));

            var methods = GetMethodsInHierarchy(provider.GetType());

            foreach (var method in methods)
            {
                if (!Attribute.IsDefined(method, typeof(ProvideAttribute)))
                    continue;

                var returnType = method.ReturnType;
                var providedInstance = method.Invoke(provider, null);

                if (providedInstance == null)
                {
                    throw new Exception(
                        $"Provider {provider.GetType().Name} returned null for {returnType.Name}");
                }

                if (_registry.ContainsKey(returnType))
                {
                    throw new Exception(
                        $"A dependency of type {returnType.Name} has already been registered.");
                }

                _registry.Add(returnType, providedInstance);

                if (_showDebugMessages)
                {
                    Debug.Log(
                        $"Registered {returnType.Name} from {provider.GetType().Name}");
                }
            }
        }


        public void Inject(object instance)
        {
            var type = instance.GetType();

            HandleFieldInjections();
            HandlePropertyInjections();
            HandleMethodInjections();

            #region HandleFieldInjections(), HandlePropertyInjections(), HandleMethodInjections()
            void HandleFieldInjections()
            {
                var injectableFields = GetFieldsInHierarchy(type)
                    .Where(field => Attribute.IsDefined(field, typeof(InjectAttribute), false));

                foreach (var injectableField in injectableFields)
                {
                    if (injectableField.GetValue(instance) != null && !injectableField.FieldType.IsValueType) 
                    {
                        Debug.LogWarning($"[Injector] Field '{injectableField.Name}' of class '{type.Name}' has already been injected.");
                        continue;
                    }

                    var fieldType = injectableField.FieldType;

                    var resolvedInstance = Resolve(fieldType)
                        ?? throw new Exception($"Failed to Inject {fieldType.Name} into {type.Name}");

                    injectableField.SetValue(instance, resolvedInstance);

                    if (_showDebugMessages)
                        Debug.Log($"Field {fieldType.Name} Injected into {type.Name}");
                }
            }

            void HandlePropertyInjections()
            {
                var injectableProperties = GetPropertiesInHierarchy(type)
                    .Where(property => Attribute.IsDefined(property, typeof(InjectAttribute), false));

                foreach (var injectableProperty in injectableProperties)
                {
                    if (injectableProperty.GetValue(instance) != null && !injectableProperty.PropertyType.IsValueType)
                    {
                        Debug.LogWarning($"[Injector] Field '{injectableProperty.Name}' of class '{type.Name}' has already been injected.");
                        continue;
                    }

                    var setter = injectableProperty.GetSetMethod(true)
                        ?? throw new InvalidOperationException(
                            $"[Injector] Cannot inject property '{injectableProperty.Name}' " +
                            $"declared in '{injectableProperty.DeclaringType.Name}' " +
                            $"because it does not have a setter."
                        );

                    var propertyType = injectableProperty.PropertyType;

                    var resolvedInstance = Resolve(propertyType)
                        ?? throw new Exception($"Failed to Inject {propertyType.Name} into {type.Name}");

                    setter.Invoke(instance, new object[] { resolvedInstance });

                    if (_showDebugMessages)
                        Debug.Log($"Property {propertyType.Name} Injected into {type.Name}");
                }
            }

            void HandleMethodInjections()
            {

                var injectableMethods = GetMethodsInHierarchy(type)
                    .Where(method => Attribute.IsDefined(method, typeof(InjectAttribute), false));

                foreach (var injectableMethod in injectableMethods)
                {
                    var requiredParameters = injectableMethod.GetParameters()
                        .Select(parameter => parameter.ParameterType).ToArray();

                    var resolvedInstances = requiredParameters.Select(Resolve).ToArray();

                    if (resolvedInstances.Any(resolvedInstance => resolvedInstance == null))
                    {
                        throw new Exception($"Failed to Inject Method: {type.Name}.{injectableMethod.Name}");
                    }

                    injectableMethod.Invoke(instance, resolvedInstances);

                    if (_showDebugMessages)
                        Debug.Log($"Injected Method: {type.Name}.{injectableMethod.Name}");
                }
            }

            #region Resolve()
            object Resolve(Type type)
            {
                _registry.TryGetValue(type, out var resolvedInstance);
                return resolvedInstance;
            }
            #endregion

            #endregion
        }


        #region static GetFieldsInHierarchy(), static GetPropertiesInHierarchy(), & static GetMethodsInHierarchy()

        private static IEnumerable<FieldInfo> GetFieldsInHierarchy(Type type)
        {
            while (type != null)
            {
                var fields = type.GetFields(k_bindingFlags | BindingFlags.DeclaredOnly);

                foreach (var field in fields)
                {
                    yield return field;
                }

                type = type.BaseType;
            }
        }


        private static IEnumerable<PropertyInfo> GetPropertiesInHierarchy(Type type)
        {
            while (type != null)
            {
                var properties = type.GetProperties(k_bindingFlags | BindingFlags.DeclaredOnly);

                foreach (var property in properties)
                {
                    yield return property;
                }

                type = type.BaseType;
            }
        }


        private static IEnumerable<MethodInfo> GetMethodsInHierarchy(Type type)
        {
            while (type != null)
            {
                var methods = type.GetMethods(k_bindingFlags | BindingFlags.DeclaredOnly);

                foreach (var method in methods)
                {
                    yield return method;
                }

                type = type.BaseType;
            }
        }
        #endregion


        public void InjectAllDependenciesAndRegisterAllProvidersInScene(Scene scene)
        {
            var monoBehaviours = FindMonoBehavioursInScene(scene);

            var providers = monoBehaviours.OfType<IDependencyProvider>();
            RegisterAllProviders(providers);

            var injectables = monoBehaviours.Where(IsInjectable);
            InjectAllDependencies(injectables);


            #region RegisterAllProviders(), IsInjectable(), InjectAllDependencies()
            void RegisterAllProviders(IEnumerable<IDependencyProvider> providers)
            {
                foreach (var provider in providers)
                {
                    RegisterAsDependencyProvider(provider);
                }
            }

            static bool IsInjectable(MonoBehaviour obj)
            {
                var members = obj.GetType().GetMembers(k_bindingFlags);
                return members.Any(member => Attribute.IsDefined(member, typeof(InjectAttribute)));
            }

            void InjectAllDependencies(IEnumerable<MonoBehaviour> injectables)
            {
                foreach (var injectable in injectables)
                {
                    Inject(injectable);
                }
            }
            #endregion
        }


        public void InjectAndRegisterAsProvider(object instance)
        {
            Inject(instance);

            if (instance is IDependencyProvider provider)
            {
                RegisterAsDependencyProvider(provider);
            }
            else if (instance is not IDependencyProvider)
            {
                Debug.LogError($"Attempted to 'InjectAndRegisterAsProvider({instance})'" +
                    $"but object '{instance}' is not marked as an IDependencyProvider");
            }
        }


        private static MonoBehaviour[] FindMonoBehaviours()
        {
            return FindObjectsByType<MonoBehaviour>();
        }


        private static MonoBehaviour[] FindMonoBehavioursInScene(Scene scene)
        {
            return scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                .ToArray();
        }


        #region Buttons for the Inspector
        public void ValidateDependencies()
        {
            var monoBehaviours = FindMonoBehaviours();
            var providers = monoBehaviours.OfType<IDependencyProvider>();
            var providedDependencies = GetProvidedDependencies(providers);

            ///// Fields /////
            var invalidDependencyFields = monoBehaviours
                .SelectMany(mb => GetFieldsInHierarchy(mb.GetType()), (mb, field) => new { mb, field })
                .Where(t => Attribute.IsDefined(t.field, typeof(InjectAttribute)))
                .Where(t => !providedDependencies.Contains(t.field.FieldType) && t.field.GetValue(t.mb) == null)
                .Select(t => 
                    $"[Validation] {t.mb.GetType().Name} is missing dependency {t.field.FieldType.Name} on GameObject {t.mb.gameObject.name}");

            ///// Properties /////
            var invalidDependenciesProperties = monoBehaviours
                .SelectMany(mb => GetPropertiesInHierarchy(mb.GetType()), (mb, property) => new { mb, property })
                .Where(t => Attribute.IsDefined(t.property, typeof(InjectAttribute)))
                .Where(t => !providedDependencies.Contains(t.property.PropertyType) && t.property.GetValue(t.mb) == null)
                .Select(t =>
                    $"[Validation] {t.mb.GetType().Name} is missing dependency {t.property.PropertyType.Name} on GameObject {t.mb.gameObject.name}");


            var invalidDependencyList = invalidDependencyFields.Concat(invalidDependenciesProperties).ToList();

            if (!invalidDependencyList.Any())
            {
                if (_showDebugMessages)
                    Debug.Log("[Validation] All dependencies are valid.");
            }
            else
            {
                Debug.LogError($"[Validation] {invalidDependencyList.Count()} dependencies are invalid.");

                foreach (var invalidDependency in invalidDependencyList)
                {
                    Debug.LogError(invalidDependency);
                }
            }


            static HashSet<Type> GetProvidedDependencies(IEnumerable<IDependencyProvider> providers)
            {
                var providedDependencies = new HashSet<Type>();

                foreach (var provider in providers)
                {
                    var methods = provider.GetType().GetMethods(k_bindingFlags);

                    foreach (var method in methods)
                    {
                        if (!Attribute.IsDefined(method, typeof(ProvideAttribute)))
                            continue;

                        var returnType = method.ReturnType;
                        providedDependencies.Add(returnType);
                    }
                }

                return providedDependencies;
            }
        }


        public void ClearDependencies()
        {
            foreach(var monoBehaviour in FindMonoBehaviours())
            {
                var type = monoBehaviour.GetType();

                ///// Fields /////
                var injectableFields = GetFieldsInHierarchy(type)
                    .Where(member => Attribute.IsDefined(member, typeof(InjectAttribute)));

                foreach (var injectableField in injectableFields)
                {
                    injectableField.SetValue(monoBehaviour, null);
                }

                ///// Properties /////
                var injectableProperties = GetPropertiesInHierarchy(type)
                    .Where(property => Attribute.IsDefined(property, typeof(InjectAttribute), false));

                foreach (var injectableProperty in injectableProperties)
                {
                    injectableProperty.SetValue(monoBehaviour, null);
                }
            }

            if (_showDebugMessages)
                Debug.Log("[Injector] Injectable Fields and Properties have been cleared.");
        }
        #endregion
    }
}