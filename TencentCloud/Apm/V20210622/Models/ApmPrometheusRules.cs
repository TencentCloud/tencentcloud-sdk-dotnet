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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class ApmPrometheusRules : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>指标匹配规则ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>指标匹配规则名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>规则生效的应用。生效于全部应用就传空字符串</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// <p>指标匹配规则状态：1(启用)、2（不启用）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>指标匹配规则</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricNameRule")]
        public string MetricNameRule{ get; set; }

        /// <summary>
        /// <p>匹配类型：0精准匹配，1前缀匹配，2后缀匹配</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricMatchType")]
        public long? MetricMatchType{ get; set; }

        /// <summary>
        /// <p>是否追加资源属性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppendResourceAttributes")]
        public bool? AppendResourceAttributes{ get; set; }

        /// <summary>
        /// 实际生效的关联记录 ID（存量 0 解析为默认关联）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssociationId")]
        public long? AssociationId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "MetricNameRule", this.MetricNameRule);
            this.SetParamSimple(map, prefix + "MetricMatchType", this.MetricMatchType);
            this.SetParamSimple(map, prefix + "AppendResourceAttributes", this.AppendResourceAttributes);
            this.SetParamSimple(map, prefix + "AssociationId", this.AssociationId);
        }
    }
}

