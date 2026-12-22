// Licensed to the .NET Foundation under one or more agreements.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign
{
    /// <summary>Prevents the component props source generator from creating a props class for the annotated component.</summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class SkipComponentPropsGenerationAttribute : Attribute
    {
    }

    /// <summary>
    /// Base class for values supplied to a component through <see cref="Microsoft.AspNetCore.Components.CascadingValue{TValue}"/>.
    /// </summary>
    public class ComponentProps
    {
        /// <summary>Metadata name of the component type this props instance targets.</summary>
        private readonly string _componentTypeName;
        public virtual string ComponentTypeName => _componentTypeName;

        private readonly HashSet<string> _setProperties = new(StringComparer.Ordinal);
        private readonly Dictionary<string, object?> _values = new(StringComparer.Ordinal);

        public ComponentProps(string componentTypeName = "") => _componentTypeName = componentTypeName;

        /// <summary>Returns whether the property was explicitly assigned by the caller.</summary>
        public bool IsSet(string propertyName) => _setProperties.Contains(propertyName);

        /// <summary>Marks a property as explicitly assigned and stores its value.</summary>
        protected void SetProperty<T>(ref T field, T value, string propertyName)
        {
            field = value;
            _setProperties.Add(propertyName);
            _values[propertyName] = value;
        }

        /// <summary>Sets a named component parameter override.</summary>
        public void SetValue<T>(string propertyName, T value)
        {
            _setProperties.Add(propertyName);
            _values[propertyName] = value;
        }

        /// <summary>Gets a named component parameter override.</summary>
        public T GetValue<T>(string propertyName, T defaultValue = default!)
            => _values.TryGetValue(propertyName, out var value) && value is T typed ? typed : defaultValue;

        internal IEnumerable<string> SetPropertyNames => _setProperties;
        internal object? GetPropertyValue(string propertyName) => _values.TryGetValue(propertyName, out var value) ? value : null;
        internal void CopySetPropertiesTo(ComponentProps target)
        {
            foreach (var propertyName in _setProperties) target.SetValue(propertyName, GetPropertyValue(propertyName));
        }
    }

    /// <summary>
    /// A named set of component property overrides supplied through a cascading value.
    /// </summary>
    public sealed class ComponentPropsCollection : IEnumerable<ComponentProps>
    {
        private readonly Dictionary<string, ComponentProps> _values = new(StringComparer.Ordinal);
        private readonly Dictionary<Type, ComponentProps> _defaults = new();

        /// <summary>Creates a collection with defaults for one or more component props types.</summary>
        public ComponentPropsCollection(params ComponentProps[] props)
        {
            foreach (var value in props)
            {
                if (value is null)
                {
                    throw new ArgumentNullException(nameof(props));
                }

                _defaults[value.GetType()] = value;
            }
        }

        /// <summary>Registers the overrides for a component instance identified by <paramref name="id" />.</summary>
        public ComponentProps this[string id]
        {
            set
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    throw new ArgumentException("A component id is required.", nameof(id));
                }

                _values[id] = value ?? throw new ArgumentNullException(nameof(value));
            }
        }

        /// <summary>Adds the default overrides for every component using this props type.</summary>
        public void Add<TProps>(TProps props)
            where TProps : ComponentProps
        {
            _defaults[typeof(TProps)] = props ?? throw new ArgumentNullException(nameof(props));
        }

        /// <summary>Adds the overrides for the component instance identified by <paramref name="id" />.</summary>
        public void Add(string id, ComponentProps props)
        {
            this[id] = props;
        }

        /// <summary>Gets the default overrides for a component props type.</summary>
        public TProps? GetDefault<TProps>()
            where TProps : ComponentProps
            => _defaults.TryGetValue(typeof(TProps), out var value) ? value as TProps : null;

        /// <summary>Gets the overrides matching both the id and component props type.</summary>
        public TProps? Get<TProps>(string? id)
            where TProps : ComponentProps
            => id is not null && _values.TryGetValue(id, out var value) ? value as TProps : null;

        internal void ApplyTo(object component, string? id)
        {
            var componentType = component.GetType();
            var componentTypeName = (componentType.IsGenericType ? componentType.GetGenericTypeDefinition() : componentType).FullName;
            foreach (var props in _defaults.Values)
            {
                Apply(props);
            }

            if (id is not null && _values.TryGetValue(id, out var namedProps))
            {
                Apply(namedProps);
            }

            void Apply(ComponentProps props)
            {
                if (!string.Equals(props.ComponentTypeName, componentTypeName, StringComparison.Ordinal))
                {
                    return;
                }

                foreach (var propertyName in props.SetPropertyNames)
                {
                    var target = componentType.GetProperty(propertyName);
                    if (target?.SetMethod is not null) target.SetValue(component, props.GetPropertyValue(propertyName));
                }
            }
        }

        internal ComponentPropsCollection Clone()
        {
            var result = new ComponentPropsCollection();
            foreach (var value in _values)
            {
                result._values.Add(value.Key, value.Value);
            }

            foreach (var value in _defaults)
            {
                result._defaults.Add(value.Key, value.Value);
            }

            return result;
        }

        internal void AddRange(ComponentPropsCollection props)
        {
            foreach (var value in props._defaults)
            {
                _defaults[value.Key] = value.Value;
            }

            foreach (var value in props._values)
            {
                _values[value.Key] = value.Value;
            }
        }

        public IEnumerator<ComponentProps> GetEnumerator()
        {
            foreach (var value in _defaults.Values)
            {
                yield return value;
            }

            foreach (var value in _values.Values)
            {
                yield return value;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public interface IComponentPropsReceiver
    {
        void ApplyCascadingProps();
    }

#pragma warning disable CS1591
    /// <summary>Legacy button configuration retained for existing Modal APIs.</summary>
    public sealed class ButtonProps : ComponentProps
    {
        public override string ComponentTypeName => "AntDesign.Button";
        private string _ariaLabel;
        public string AriaLabel { get => _ariaLabel; set => SetProperty(ref _ariaLabel, value, nameof(AriaLabel)); }
        private Color _color = Color.None;
        public Color Color { get => _color; set => SetProperty(ref _color, value, nameof(Color)); }
        private bool _block;
        public bool Block { get => _block; set => SetProperty(ref _block, value, nameof(Block)); }
        private RenderFragment _childContent;
        public RenderFragment ChildContent { get => _childContent; set => SetProperty(ref _childContent, value, nameof(ChildContent)); }
        private bool _danger;
        public bool Danger { get => _danger; set => SetProperty(ref _danger, value, nameof(Danger)); }
        private bool _disabled;
        public bool Disabled { get => _disabled; set => SetProperty(ref _disabled, value, nameof(Disabled)); }
        private bool _ghost;
        public bool Ghost { get => _ghost; set => SetProperty(ref _ghost, value, nameof(Ghost)); }
        private string _htmlType = "button";
        public string HtmlType { get => _htmlType; set => SetProperty(ref _htmlType, value, nameof(HtmlType)); }
        private string _icon;
        public string Icon { get => _icon; set => SetProperty(ref _icon, value, nameof(Icon)); }
        private string _iconFont;
        public string IconFont { get => _iconFont; set => SetProperty(ref _iconFont, value, nameof(IconFont)); }
        private bool _loading;
        public bool Loading { get => _loading; set => SetProperty(ref _loading, value, nameof(Loading)); }
        private bool _autoLoading;
        public bool AutoLoading { get => _autoLoading; set => SetProperty(ref _autoLoading, value, nameof(AutoLoading)); }
        private EventCallback<MouseEventArgs> _onClick;
        public EventCallback<MouseEventArgs> OnClick { get => _onClick; set => SetProperty(ref _onClick, value, nameof(OnClick)); }
        private bool _onClickStopPropagation = true;
        public bool OnClickStopPropagation { get => _onClickStopPropagation; set => SetProperty(ref _onClickStopPropagation, value, nameof(OnClickStopPropagation)); }
        private ButtonShape _shape = ButtonShape.Rectangle;
        public ButtonShape Shape { get => _shape; set => SetProperty(ref _shape, value, nameof(Shape)); }
        private ButtonSize _size = ButtonSize.Default;
        public ButtonSize Size { get => _size; set => SetProperty(ref _size, value, nameof(Size)); }
        private ButtonType? _type = ButtonType.Default;
        public ButtonType? Type { get => _type; set => SetProperty(ref _type, value, nameof(Type)); }
        private bool _noSpanWrap;
        public bool NoSpanWrap { get => _noSpanWrap; set => SetProperty(ref _noSpanWrap, value, nameof(NoSpanWrap)); }
    }
#pragma warning restore CS1591
}
