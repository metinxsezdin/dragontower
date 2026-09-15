using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using DragonTower.Logic;

namespace DragonTower.Tests
{
    public class PlayworksNamingTests
    {
        // Playworks Develop build'inin izleme kodu, adı 'I' ile başlayan property getter'ları
        // için bozuk JS üretiyor: TRACE( "X#IsEmpty"#get", this ) → siyah ekran. Metotlar sorunsuz.
        [Test]
        public void NoPropertyNameStartsWithI()
        {
            const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic |
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            var offenders = new List<string>();
            foreach (var asm in new[] { typeof(DragonTowerInfo).Assembly, typeof(Tween).Assembly })
                foreach (var type in asm.GetTypes())
                    foreach (var prop in type.GetProperties(All))
                        if (prop.Name.StartsWith("I")) offenders.Add(type.FullName + "." + prop.Name);
            Assert.IsEmpty(offenders, "Playworks TRACE bozulur; metoda çevir veya yeniden adlandır");
        }
    }
}
