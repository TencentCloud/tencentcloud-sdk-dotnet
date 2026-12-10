/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ColVO : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 字段名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColName")]
        public string ColName{ get; set; }

        /// <summary>
        /// 字段属性类型: 0-DIMENSION 1-MEASURE
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColAttributeType")]
        public long? ColAttributeType{ get; set; }

        /// <summary>
        /// 字段类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColType")]
        public string ColType{ get; set; }

        /// <summary>
        /// 字段描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColDesc")]
        public string ColDesc{ get; set; }

        /// <summary>
        /// 是否分区字段
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionCol")]
        public bool? PartitionCol{ get; set; }

        /// <summary>
        /// 字典表ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictCodeId")]
        public string DictCodeId{ get; set; }

        /// <summary>
        /// 字典表中文名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictCodeName")]
        public string DictCodeName{ get; set; }

        /// <summary>
        /// 时间精度: 1-YEAR 2-MONTH 3-DAY 4-HOUR 5-MINUTE 6-SECOND 7-MILLISECOND 8-WEEK 9-QUARTER -999-UNKNOW
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimePrecision")]
        public long? TimePrecision{ get; set; }

        /// <summary>
        /// 关联维度标识
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DimensionName")]
        public string DimensionName{ get; set; }

        /// <summary>
        /// 关联维度名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DimensionLabel")]
        public string DimensionLabel{ get; set; }

        /// <summary>
        /// 是否选中
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Selected")]
        public bool? Selected{ get; set; }

        /// <summary>
        /// 是否表达式字段
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExpression")]
        public bool? IsExpression{ get; set; }

        /// <summary>
        /// 表达式
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Expression")]
        public string Expression{ get; set; }

        /// <summary>
        /// 表达式字段ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpressionId")]
        public string ExpressionId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ColName", this.ColName);
            this.SetParamSimple(map, prefix + "ColAttributeType", this.ColAttributeType);
            this.SetParamSimple(map, prefix + "ColType", this.ColType);
            this.SetParamSimple(map, prefix + "ColDesc", this.ColDesc);
            this.SetParamSimple(map, prefix + "PartitionCol", this.PartitionCol);
            this.SetParamSimple(map, prefix + "DictCodeId", this.DictCodeId);
            this.SetParamSimple(map, prefix + "DictCodeName", this.DictCodeName);
            this.SetParamSimple(map, prefix + "TimePrecision", this.TimePrecision);
            this.SetParamSimple(map, prefix + "DimensionName", this.DimensionName);
            this.SetParamSimple(map, prefix + "DimensionLabel", this.DimensionLabel);
            this.SetParamSimple(map, prefix + "Selected", this.Selected);
            this.SetParamSimple(map, prefix + "IsExpression", this.IsExpression);
            this.SetParamSimple(map, prefix + "Expression", this.Expression);
            this.SetParamSimple(map, prefix + "ExpressionId", this.ExpressionId);
        }
    }
}

