using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace AntDesign.Internal
{
    // Keep closing content mounted and first-time content hidden until the
    // browser can measure it. Only the most recent motion may commit visibility.
    internal sealed class CollapseMotion
    {
        private bool? _expanded;
        private int _revision;
        private bool _pending;

        public bool Hidden { get; private set; }
        public bool Moving { get; private set; }

        public void Prepare(bool expanded, bool animate)
        {
            if (!animate || !_expanded.HasValue)
            {
                Reset(expanded, !expanded);
            }
            else if (_expanded != expanded)
            {
                _revision++;
                _expanded = expanded;
                _pending = Moving = true;
                if (!expanded) Hidden = false;
            }
        }

        public void Reset(bool expanded, bool hidden)
        {
            _revision++;
            _expanded = expanded;
            Hidden = hidden;
            _pending = Moving = false;
        }

        public async Task<bool> RunAsync(ElementReference element, string hiddenClass, Func<string, object[], Task> invoke)
        {
            if (!_pending) return false;

            _pending = false;
            var revision = _revision;
            var expanded = _expanded.Value;
            await invoke(JSInteropConstants.CollapseHelper.Toggle, new object[] { element, expanded, hiddenClass });
            if (revision != _revision) return false;

            Hidden = !expanded;
            Moving = false;
            return true;
        }
    }
}
