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

    public class AnalysisSpaceResourceItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源类型枚举：TABLE=数据表；SEMANTIC_MODEL=指标模型；ENTITY=本体实体；LOGICAL_VIEW=逻辑视图。其他值返回 InvalidParameter.InvalidParameter。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// <p>资源稳定唯一标识。TABLE 时为 catalog.schema.table 三段全名；SEMANTIC_MODEL 时为指标模型 ID 字符串；ENTITY 时为实体名称，例如 order_entity；LOGICAL_VIEW 时为逻辑视图 ID 的 int64 字符串形式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>直连TABLE类型数据的数据源id，非直连TABLE此字段为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionId")]
        public string ConnectionId{ get; set; }

        /// <summary>
        /// <p>判断是否是外部数据（联邦型/直连型）-表专用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExternal")]
        public bool? IsExternal{ get; set; }

        /// <summary>
        /// <p>数据目录来源。METALAKE（专业版tclake）/ CONNECTION（分析版Linked Catalog）/ SETATS（Setats元数据）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogSource")]
        public string CatalogSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ConnectionId", this.ConnectionId);
            this.SetParamSimple(map, prefix + "IsExternal", this.IsExternal);
            this.SetParamSimple(map, prefix + "CatalogSource", this.CatalogSource);
        }
    }
}

