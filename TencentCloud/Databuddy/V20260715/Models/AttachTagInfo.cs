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

    public class AttachTagInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>标签ID（必填）；来源：ListTags 返回的 Items[].TagId；Type=2（自定义标签）且 CreateCustomTag=true 时可传 0，服务端按 TagName 自动创建</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagId")]
        public long? TagId{ get; set; }

        /// <summary>
        /// <p>标签名称；Type=2 且 CreateCustomTag=true 时必填，服务端按名称 findOrCreate；其他类型可选，仅用于日志/展示</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagName")]
        public string TagName{ get; set; }

        /// <summary>
        /// <p>标签值ID；来源：ListTags 返回的 Items[].TagValues[].TagValueId；Type=1 必须已存在；Type=2 可传 0（按 TagValue 自动创建，每次只创建一个）；Type=3 可为 0；Type=4 传 0</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValueId")]
        public long? TagValueId{ get; set; }

        /// <summary>
        /// <p>标签值内容；Type=1 必须已存在；Type=2 非空时自动创建对应标签值；Type=3 可为空；Type=4 留空</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagValue")]
        public string TagValue{ get; set; }

        /// <summary>
        /// <p>标签类型（必填）；枚举值：1-治理标签（标签和标签值必须已存在），2-自定义标签（CreateCustomTag=true 时自动创建），3-属性标签（只校验标签存在），4-脱敏标签（只校验标签存在，无标签值）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>是否自动创建自定义标签（仅 Type=2 有效）；true=TagName 不存在时自动创建，TagValue 非空时自动创建标签值；false=不自动创建，TagId 必须已存在</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateCustomTag")]
        public bool? CreateCustomTag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TagId", this.TagId);
            this.SetParamSimple(map, prefix + "TagName", this.TagName);
            this.SetParamSimple(map, prefix + "TagValueId", this.TagValueId);
            this.SetParamSimple(map, prefix + "TagValue", this.TagValue);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "CreateCustomTag", this.CreateCustomTag);
        }
    }
}

