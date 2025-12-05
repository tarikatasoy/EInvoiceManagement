using System.Xml.Linq;
using EInvoiceManagement.Data.Entities;

namespace EInvoiceManagement.Business.Services
{
    public interface IUblGeneratorService
    {
        string GenerateInvoiceXml(Invoice invoice);
    }

    public class UblGeneratorService : IUblGeneratorService
    {
        public string GenerateInvoiceXml(Invoice invoice)
        {
            // UBL-TR Namespace Tanımları
            XNamespace xmlns = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
            XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
            XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";

            var doc = new XDocument(
                new XElement(xmlns + "Invoice",
                    new XAttribute(XNamespace.Xmlns + "cac", cac),
                    new XAttribute(XNamespace.Xmlns + "cbc", cbc),

                    // Fatura Başlık Bilgileri
                    new XElement(cbc + "UBLVersionID", "2.1"),
                    new XElement(cbc + "CustomizationID", "TR1.2"),
                    new XElement(cbc + "ProfileID", "TEMELFATURA"),
                    new XElement(cbc + "ID", invoice.DocumentId),
                    new XElement(cbc + "CopyIndicator", "false"),
                    new XElement(cbc + "UUID", Guid.NewGuid().ToString()),
                    new XElement(cbc + "IssueDate", invoice.InvoiceDate.ToString("yyyy-MM-dd")),

                    // Satıcı Bilgileri (AccountingSupplierParty)
                    new XElement(cac + "AccountingSupplierParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyIdentification",
                                new XElement(cbc + "ID", new XAttribute("schemeID", "VKN"), invoice.Vkn)
                            ),
                            new XElement(cac + "PartyName",
                                new XElement(cbc + "Name", invoice.SupplierName)
                            )
                        )
                    ),

                    // Alıcı Bilgileri (AccountingCustomerParty)
                    new XElement(cac + "AccountingCustomerParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyIdentification",
                                new XElement(cbc + "ID", new XAttribute("schemeID", "VKN"), invoice.CustomerVkn)
                            ),
                            new XElement(cac + "PartyName",
                                new XElement(cbc + "Name", invoice.CustomerName)
                            )
                        )
                    ),

                    // Tutar Bilgileri (LegalMonetaryTotal)
                    new XElement(cac + "LegalMonetaryTotal",
                        new XElement(cbc + "LineExtensionAmount", new XAttribute("currencyID", "TRY"), invoice.TotalAmount),
                        new XElement(cbc + "TaxExclusiveAmount", new XAttribute("currencyID", "TRY"), invoice.TotalAmount * 0.18m),
                        new XElement(cbc + "TaxInclusiveAmount", new XAttribute("currencyID", "TRY"), invoice.TotalAmount * 1.18m),
                        new XElement(cbc + "PayableAmount", new XAttribute("currencyID", "TRY"), invoice.TotalAmount * 1.18m)
                    )
                )
            );

            return doc.ToString();
        }
    }
}