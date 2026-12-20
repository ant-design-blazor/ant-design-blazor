// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AntDesign.JsInterop
{
    public class DomEventSubscriptionStore : ConcurrentDictionary<DomEventKey, List<DomEventSubscription>>
    {
        public (DomEventKey key, DomEventSubscription subscription) FindDomEventSubscription(string id)
        {
            DomEventKey key = null;
            DomEventSubscription subscription = null;

            foreach (var (k, subscriptionList) in this)
            {
                key = k;

                lock (subscriptionList)
                {
                    foreach (var item in subscriptionList)
                    {
                        if (item.Id == id)
                        {
                            subscription = item;
                            break;
                        }
                    }
                }

                if (subscription != null)
                    break;
            }
            return (key, subscription);
        }
    }

    public class DomEventSubscription
    {
        public Delegate Delegate { get; }
        public Type Type { get; }
        public string Id { get; }
        public bool IsAsync { get; }

        internal Func<string, Task> InvokeJsonAsync { get; }

        public DomEventSubscription(Delegate @delegate, Type type, string id, bool isAsync = false)
            : this(@delegate, type, id, isAsync, null)
        {
        }

        internal DomEventSubscription(Delegate @delegate, Type type, string id, bool isAsync, Func<string, Task> invokeJsonAsync)
        {
            Delegate = @delegate;
            Type = type;
            Id = id;
            IsAsync = isAsync;
            InvokeJsonAsync = invokeJsonAsync;
        }
    }

    public record DomEventKey(string Selector, string EventName, string ListenerId)
    {
        public override string ToString()
        {
            return $"{Selector}-{EventName}-{ListenerId}";
        }
    }
}
