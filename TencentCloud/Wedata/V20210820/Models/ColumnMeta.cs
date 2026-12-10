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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class ColumnMeta : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 字段英文名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameEn")]
        public string NameEn{ get; set; }

        /// <summary>
        /// 字段中文名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameCn")]
        public string NameCn{ get; set; }

        /// <summary>
        /// 字段类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 字段描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 字段序号
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Position")]
        public long? Position{ get; set; }

        /// <summary>
        /// 是否为分区字段
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPartition")]
        public bool? IsPartition{ get; set; }

        /// <summary>
        /// 字段名
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// HBase列簇属性集合
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ColumnFamiliesFieldSet")]
        public Pair[] ColumnFamiliesFieldSet{ get; set; }

        /// <summary>
        /// 对应码表字典ID
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictionaryId")]
        public string DictionaryId{ get; set; }

        /// <summary>
        /// 对应码表字典名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DictionaryName")]
        public string DictionaryName{ get; set; }

        /// <summary>
        /// 安全等级：名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelName")]
        public string LevelName{ get; set; }

        /// <summary>
        /// 安全等级：值范围1-10
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LevelRank")]
        public long? LevelRank{ get; set; }

        /// <summary>
        /// influxdb字段类别
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InfluxCategory")]
        public string InfluxCategory{ get; set; }

        /// <summary>
        /// 字段使用说明
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Specification")]
        public string Specification{ get; set; }

        /// <summary>
        /// 目录名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CategoryName")]
        public string CategoryName{ get; set; }

        /// <summary>
        /// 源类型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginType")]
        public string OriginType{ get; set; }

        /// <summary>
        /// 列绑定的指标信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndicatorBase")]
        public IndicatorBaseSimpleInfo IndicatorBase{ get; set; }

        /// <summary>
        /// 列绑定的维度信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetDim")]
        public AssetDim AssetDim{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NameEn", this.NameEn);
            this.SetParamSimple(map, prefix + "NameCn", this.NameCn);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Position", this.Position);
            this.SetParamSimple(map, prefix + "IsPartition", this.IsPartition);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArrayObj(map, prefix + "ColumnFamiliesFieldSet.", this.ColumnFamiliesFieldSet);
            this.SetParamSimple(map, prefix + "DictionaryId", this.DictionaryId);
            this.SetParamSimple(map, prefix + "DictionaryName", this.DictionaryName);
            this.SetParamSimple(map, prefix + "LevelName", this.LevelName);
            this.SetParamSimple(map, prefix + "LevelRank", this.LevelRank);
            this.SetParamSimple(map, prefix + "InfluxCategory", this.InfluxCategory);
            this.SetParamSimple(map, prefix + "Specification", this.Specification);
            this.SetParamSimple(map, prefix + "CategoryName", this.CategoryName);
            this.SetParamSimple(map, prefix + "OriginType", this.OriginType);
            this.SetParamObj(map, prefix + "IndicatorBase.", this.IndicatorBase);
            this.SetParamObj(map, prefix + "AssetDim.", this.AssetDim);
        }
    }
}

