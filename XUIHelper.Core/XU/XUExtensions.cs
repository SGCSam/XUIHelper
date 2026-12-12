using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XUIHelper.Core
{
    public static class XUExtensions
    {
        // V8 sharing compares actual property definitions and ordered values.
        // Keep the legacy lookup unchanged for callers outside V8.
        internal static int? TryGetV8PropertiesListIndex(this List<List<XUProperty>> arrays, List<XUProperty> properties)
        {
            for (int i = 0; i < arrays.Count; i++)
            {
                if (V8PropertyValuesEqual(arrays[i], properties))
                {
                    return i;
                }
            }

            return null;
        }

        private static bool V8PropertyValuesEqual(object? left, object? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }

            if (left is XUProperty || right is XUProperty)
            {
                return left is XUProperty leftProperty && right is XUProperty rightProperty &&
                    ReferenceEquals(leftProperty.PropertyDefinition, rightProperty.PropertyDefinition) &&
                    V8PropertyValuesEqual(leftProperty.Value, rightProperty.Value);
            }

            if (left is System.Collections.IList || right is System.Collections.IList)
            {
                if (left is not System.Collections.IList leftList ||
                    right is not System.Collections.IList rightList ||
                    leftList.Count != rightList.Count)
                {
                    return false;
                }

                for (int i = 0; i < leftList.Count; i++)
                {
                    if (!V8PropertyValuesEqual(leftList[i], rightList[i]))
                    {
                        return false;
                    }
                }

                return true;
            }

            // Match existing value-table equality for scalar and geometry types.
            return object.Equals(left, right);
        }

        internal static int GetV8PropertyEntryCount(this List<XUProperty> properties)
        {
            int count = 0;
            foreach (XUProperty property in properties)
            {
                if (property.PropertyDefinition.FlagsSet.Contains(XUPropertyDefinitionFlags.Indexed))
                {
                    if (property.Value is not System.Collections.IList values || values.Count == 0)
                    {
                        throw new System.IO.InvalidDataException(
                            $"Indexed property '{property.PropertyDefinition.Name}' requires a non-empty list.");
                    }

                    count = checked(count + values.Count);
                }
                else
                {
                    count = checked(count + 1);
                }
            }

            return count;
        }

        public static int? TryGetPropertiesListIndex(this List<List<XUProperty>> propertiesList, List<XUProperty> propertiesToFind)
        {
            int addedPropertiesIndex = 0;
            foreach (List<XUProperty> addedProperties in propertiesList)
            {
                if (addedProperties.Count == propertiesToFind.Count)
                {
                    bool allMatch = true;
                    for (int i = 0; i < addedProperties.Count; i++)
                    {
                        if (!addedProperties[i].Value.Equals(propertiesToFind[i].Value))
                        {
                            allMatch = false;
                            break;
                        }

                        if (addedProperties[i].PropertyDefinition != propertiesToFind[i].PropertyDefinition)
                        {
                            allMatch = false;
                            break;
                        }
                    }

                    if (allMatch)
                    {
                        return addedPropertiesIndex;
                    }
                }

                addedPropertiesIndex++;
            }

            return null;
        }
    }
}
