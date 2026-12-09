using System.Collections.Generic;

namespace MDD4All.MCP4EA.DataModels.Contracts.Mapping
{
    public class ElementInfo
    {
        public string Guid { get; set; } = string.Empty;

        // Enterprise Architect's internal numeric ID, needed to set the ClassifierID of other
        // elements (e.g. an Attribute, Parameter or Port/Part typed by this element).
        public int ElementId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string? Stereotype { get; set; }

        public string Notes { get; set; } = string.Empty;

        // Element ID of the classifying element (e.g. for a typed Port/Part), 0 if unset.
        public int ClassifierId { get; set; }

        // Element ID of the type of a Port, ActionPin or ActivityParameter (EA's PropertyType, the
        // "Type" field of the element's properties dialog), 0 if unset. For these embedded
        // elements the type lives here, not in ClassifierId.
        public int PropertyType { get; set; }

        // Element ID of the nesting parent element, 0 when this element sits directly under a
        // package (ParentPackageGuid) rather than nested inside another element. Needed to
        // re-nest an existing element via update_element's parentId, mirroring ClassifierId.
        public int ParentId { get; set; }

        // Numeric subtype qualifying Type, meaning depends on Type - e.g. for StateNode
        // 100 = ActivityInitial, 101 = ActivityFinal; for Class 1 = Parameterised, 2 = Instantiated,
        // 3 = Both; 0 is the default/unset value for most types.
        public int SubType { get; set; }

        public string? ParentPackageGuid { get; set; }

        public string? ParentElementGuid { get; set; }

        public List<ChildReference> ChildElements { get; set; } = new List<ChildReference>();

        // Elements embedded within this element (e.g. Ports, Pins on an Activity/Part) - kept
        // separate from ChildElements since Enterprise Architect itself distinguishes them from
        // regular nested children.
        public List<ChildReference> EmbeddedElements { get; set; } = new List<ChildReference>();

        public List<AttributeInfo> Attributes { get; set; } = new List<AttributeInfo>();

        public List<OperationInfo> Operations { get; set; } = new List<OperationInfo>();

        public List<TaggedValueInfo> TaggedValues { get; set; } = new List<TaggedValueInfo>();

        // Object elements (Type = "Object") carry their instance data as RunState variables
        // rather than as Attributes - see ElementManipulationExtensions.SetRunStateValue.
        public List<RunStateInfo> RunStates { get; set; } = new List<RunStateInfo>();

        public List<ConnectorReference> Connectors { get; set; } = new List<ConnectorReference>();

        // Diagrams on which this element is displayed; can be empty since
        // model and view are separate concerns in Enterprise Architect.
        public List<ChildReference> UsedInDiagrams { get; set; } = new List<ChildReference>();
    }
}
