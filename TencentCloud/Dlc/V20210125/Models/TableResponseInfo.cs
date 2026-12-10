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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class TableResponseInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>数据表基本信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableBaseInfo")]
        public TableBaseInfo TableBaseInfo{ get; set; }

        /// <summary>
        /// <p>数据表列信息。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Columns")]
        public Column[] Columns{ get; set; }

        /// <summary>
        /// <p>数据表分块信息。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Partitions")]
        public Partition[] Partitions{ get; set; }

        /// <summary>
        /// <p>数据存储路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// <p>数据表属性信息。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Properties")]
        public Property[] Properties{ get; set; }

        /// <summary>
        /// <p>数据表更新时间, 单位: ms。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public string ModifiedTime{ get; set; }

        /// <summary>
        /// <p>数据表创建时间,单位: ms。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>数据格式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputFormat")]
        public string InputFormat{ get; set; }

        /// <summary>
        /// <p>数据表存储大小（单位：Byte）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSize")]
        public long? StorageSize{ get; set; }

        /// <summary>
        /// <p>数据表行数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordCount")]
        public long? RecordCount{ get; set; }

        /// <summary>
        /// <p>xxxx</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MapMaterializedViewName")]
        public string MapMaterializedViewName{ get; set; }

        /// <summary>
        /// <p>访问热点</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeatValue")]
        public long? HeatValue{ get; set; }

        /// <summary>
        /// <p>InputFormat的缩写</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputFormatShort")]
        public string InputFormatShort{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "TableBaseInfo.", this.TableBaseInfo);
            this.SetParamArrayObj(map, prefix + "Columns.", this.Columns);
            this.SetParamArrayObj(map, prefix + "Partitions.", this.Partitions);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamArrayObj(map, prefix + "Properties.", this.Properties);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "InputFormat", this.InputFormat);
            this.SetParamSimple(map, prefix + "StorageSize", this.StorageSize);
            this.SetParamSimple(map, prefix + "RecordCount", this.RecordCount);
            this.SetParamSimple(map, prefix + "MapMaterializedViewName", this.MapMaterializedViewName);
            this.SetParamSimple(map, prefix + "HeatValue", this.HeatValue);
            this.SetParamSimple(map, prefix + "InputFormatShort", this.InputFormatShort);
        }
    }
}

