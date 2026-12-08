#if NET10_COMPAT_TESTS
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Windows.Data;
using MeisterGeister.Logic.Extensions;
using MeisterGeister.ViewModel.Bodenplan.Logic;
using Xunit;

namespace MeisterGeister.Compatibility.Tests
{
    public class KampfFehlerTests
    {
        // Issue #68: Die Listenansicht stürzte ab, wenn genau ein Manöver entfernt wurde.
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void RemoveRangeMeldetEntfernenAnListenansicht(int anzahl)
        {
            var liste = new ExtendedObservableCollection<string>(new[] { "a", "b", "c" });
            var ansicht = new ListCollectionView(liste);
            var ereignisse = new List<NotifyCollectionChangedEventArgs>();
            liste.CollectionChangedExtended += (s, e) => ereignisse.Add(e);

            liste.RemoveRange(liste.Skip(1).Take(anzahl).ToList());

            Assert.Equal(3 - anzahl, ansicht.Count);
            var ereignis = Assert.Single(ereignisse);
            Assert.Equal(NotifyCollectionChangedAction.Remove, ereignis.Action);
            Assert.Null(ereignis.NewItems);
            Assert.Equal(anzahl, ereignis.OldItems.Count);
        }

        // Issue #64: Ein Fehler beim Speichern darf die vorhandene Datei nicht zerstören.
        [Fact]
        public void FehlgeschlagenesSpeichernLässtVorhandeneDateiUnverändert()
        {
            string ordner = Directory.CreateTempSubdirectory().FullName;
            try
            {
                string datei = Path.Combine(ordner, "karte.xml");
                File.WriteAllText(datei, "alter Inhalt");
                var objekte = new ObservableCollection<BattlegroundBaseObject> { new NichtSerialisierbar() };

                string fehler = new BattlegroundXMLLoadSave().SaveMapToXML(objekte, datei, false, new List<double>(), false);

                Assert.NotNull(fehler);

                Assert.Equal("alter Inhalt", File.ReadAllText(datei));
                Assert.Equal(datei, Assert.Single(Directory.GetFiles(ordner)));
            }
            finally
            {
                Directory.Delete(ordner, true);
            }
        }

        // Dem XmlSerializer unbekannter Typ, löst beim Speichern eine InvalidOperationException aus.
        private sealed class NichtSerialisierbar : BattlegroundBaseObject
        {
            public override string ObjectName { get { return "Test"; } }
            public override void MoveObject(double deltaX, double deltaY, bool stickAtCursor) { }
            public override void RunBeforeXMLSerialization() { }
            public override void RunAfterXMLDeserialization() { }
        }
    }
}
#endif
