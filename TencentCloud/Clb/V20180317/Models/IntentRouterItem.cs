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

namespace TencentCloud.Clb.V20180317.Models
{
    using System.Collections.Generic;

    public class IntentRouterItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>创建时间（ISO 8601格式）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>意图路由ID（ir-xxx格式）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentRouterId")]
        public string IntentRouterId{ get; set; }

        /// <summary>
        /// <p>路由名称（例如 IntentRouter/customer-support）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteName")]
        public string RouteName{ get; set; }

        /// <summary>
        /// <p>意图路由描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouterDescribe")]
        public string RouterDescribe{ get; set; }

        /// <summary>
        /// <p>状态。</p><p>枚举值：</p><ul><li>Provisioning：创建中</li><li>Active：正常</li><li>Configuring：配置中</li><li>ConfigureFailed：配置失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>分层配置列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tiers")]
        public IntentRouterTierItem[] Tiers{ get; set; }

        /// <summary>
        /// <p>意图路由使用决策模型配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DecisionModelConfig")]
        public IntentRouterDecisionModelConfig DecisionModelConfig{ get; set; }

        /// <summary>
        /// <p>更新时间（ISO 8601格式）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }

        /// <summary>
        /// <p>兜底置信度阈值，范围 [0, 1]。</p><p>取值范围：[0, 1]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DecisionThreshold")]
        public float? DecisionThreshold{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "IntentRouterId", this.IntentRouterId);
            this.SetParamSimple(map, prefix + "RouteName", this.RouteName);
            this.SetParamSimple(map, prefix + "RouterDescribe", this.RouterDescribe);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Tiers.", this.Tiers);
            this.SetParamObj(map, prefix + "DecisionModelConfig.", this.DecisionModelConfig);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
            this.SetParamSimple(map, prefix + "DecisionThreshold", this.DecisionThreshold);
        }
    }
}

