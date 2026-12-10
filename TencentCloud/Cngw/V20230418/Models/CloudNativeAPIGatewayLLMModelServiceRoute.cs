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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CloudNativeAPIGatewayLLMModelServiceRoute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>生效的路由策略，数组中必须恰好填写一项。顶层支持 Weighted（权重）、ModelName（模型名称）、IntentRoute（意图识别）、LatencyPriority（延迟优先）、TokenLengthRoute（Token 长度）、CacheAwareRoute（缓存感知）和 Auto（智能路由）。TokenLengthRoute 的二级目标支持 ModelService（固定模型服务）、Weighted 和 LatencyPriority。选择 Auto 时须填写 AutoRouteConfig，网关版本须为 3.9.9 或更高并支持智能路由。开启 AUTO 智能压缩时，场景须为文本生成（Chat）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelectedTypes")]
        public string[] SelectedTypes{ get; set; }

        /// <summary>
        /// <p>权重路由配置，最多10个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeightedConfig")]
        public CloudNativeAPIGatewayLLMModelServiceRouteWeightedStrategy[] WeightedConfig{ get; set; }

        /// <summary>
        /// <p>模型名称路由配置，最多10个</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNameConfig")]
        public CloudNativeAPIGatewayLLMModelServiceRouteModelNameStrategy[] ModelNameConfig{ get; set; }

        /// <summary>
        /// <p>意图识别</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentRouteConfig")]
        public AIGWIntentRoute IntentRouteConfig{ get; set; }

        /// <summary>
        /// <p>延迟路由</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LatencyPriorityConfig")]
        public AIGWLatencyPriorityConfig LatencyPriorityConfig{ get; set; }

        /// <summary>
        /// <p>前缀缓存感知路由</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheAwareRouteConfig")]
        public AIGWCacheAwareRouteConfig CacheAwareRouteConfig{ get; set; }

        /// <summary>
        /// <p>token 长度路</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenLengthRouteConfig")]
        public AIGWTokenLengthRoute TokenLengthRouteConfig{ get; set; }

        /// <summary>
        /// <p>路由会话亲和配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteSessionAffinityConfig")]
        public AIGWRouteSessionAffinityConfig RouteSessionAffinityConfig{ get; set; }

        /// <summary>
        /// <p>AUTO 智能路由配置。SelectedTypes 为 Auto 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRouteConfig")]
        public AIGWAutoRouteConfig AutoRouteConfig{ get; set; }

        /// <summary>
        /// <p>模型名称匹配是否忽略大小写。开启后按 ModelName 路由时，请求模型名与 MatchModelName 规则比较不区分大小写。仅网关版本 &gt;= 3.9.9 支持，低版本返回该字段为 null。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaseInsensitive")]
        public bool? CaseInsensitive{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "SelectedTypes.", this.SelectedTypes);
            this.SetParamArrayObj(map, prefix + "WeightedConfig.", this.WeightedConfig);
            this.SetParamArrayObj(map, prefix + "ModelNameConfig.", this.ModelNameConfig);
            this.SetParamObj(map, prefix + "IntentRouteConfig.", this.IntentRouteConfig);
            this.SetParamObj(map, prefix + "LatencyPriorityConfig.", this.LatencyPriorityConfig);
            this.SetParamObj(map, prefix + "CacheAwareRouteConfig.", this.CacheAwareRouteConfig);
            this.SetParamObj(map, prefix + "TokenLengthRouteConfig.", this.TokenLengthRouteConfig);
            this.SetParamObj(map, prefix + "RouteSessionAffinityConfig.", this.RouteSessionAffinityConfig);
            this.SetParamObj(map, prefix + "AutoRouteConfig.", this.AutoRouteConfig);
            this.SetParamSimple(map, prefix + "CaseInsensitive", this.CaseInsensitive);
        }
    }
}

