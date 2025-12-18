using System.Collections.Generic;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Singleton;

/* Статический класс, что бы к нему и из него можно было читать из любого объекта
    В нем можно зарегать и в нужный момент достать контекст выполнения или текущее состояние определенного объекта
    
    Session Context может быть заменен на этот класс,
    а все хардкодные поля храняться как значения соответствующих attributeName
 */

public static class AppContainer
{
    private Dictionary<string, object> _strategy;
    void Register<T>(string attributeName, T obj)
    {
        _strategy.Add(attributeName, obj);
    }

    public static T Resolve<T>(string attributeName)
    {
        return (T)_strategy(attributeName);
    }
}