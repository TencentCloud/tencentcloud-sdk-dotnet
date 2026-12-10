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

    public class CreateCloudNativeAPIGatewayLLMModelAPIRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关 id。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>模型 API 名称，最长 60 字符。同一网关下唯一。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>业务场景。</p><p>枚举值：</p><ul><li>Chat：聊天</li><li>Image：图像（需要网关版本 ≥ 3.9.3）</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// <p>请求协议（小写）。当前仅支持：</p><ul><li>openai</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestProtocol")]
        public string RequestProtocol{ get; set; }

        /// <summary>
        /// <p>关联的模型服务 ID 列表，长度 1-10。</p><p>注：字段名建议改为 ModelServiceIds，当前保留用于兼容。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListModelServiceId")]
        public string[] ListModelServiceId{ get; set; }

        /// <summary>
        /// <p>路由列表，至少 1 条。每条包含 Methods/Paths/Hosts 等 Kong 路由属性。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteList")]
        public DefaultKongRoute[] RouteList{ get; set; }

        /// <summary>
        /// <p>统一前缀路径（可选）。例如 /v1/openai。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasePath")]
        public string BasePath{ get; set; }

        /// <summary>
        /// <p>模型 API 描述。最长 200 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 多模型服务路由策略。AUTO 智能压缩通过 AutoRouteConfig.CompressionEnabled 控制；修改路由为整体替换，不传此开关视为关闭智能压缩。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceRoute")]
        public CloudNativeAPIGatewayLLMModelServiceRoute ModelServiceRoute{ get; set; }

        /// <summary>
        /// <p>Header 路由匹配规则。当前仅支持 Operator=exact。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchHeaders")]
        public AIGWKVMatch[] MatchHeaders{ get; set; }

        /// <summary>
        /// <p>是否启用跨服务 Fallback。开启后需提供 CrossServiceFallbackConfig。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCrossServiceFallback")]
        public bool? EnableCrossServiceFallback{ get; set; }

        /// <summary>
        /// <p>跨服务 Fallback 配置。EnableCrossServiceFallback=true 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossServiceFallbackConfig")]
        public AIGWCrossServiceFallbackConfig CrossServiceFallbackConfig{ get; set; }

        /// <summary>
        /// <p>标签过滤策略。需要网关版本 ≥ 3.9.4。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilter")]
        public AIGWTagFilter TagFilter{ get; set; }

        /// <summary>
        /// <p>日志输出配置（请求/响应 payload 落 LLM Log）。需要网关版本 ≥ 3.9.4。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public AIGWLogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>Rerank场景最大文档数高级配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDocumentsConfig")]
        public AIGWRerankMaxDocumentsConfig MaxDocumentsConfig{ get; set; }

        /// <summary>
        /// 敏感信息路由配置。PolicyIds 可选择已启用且生效范围覆盖本模型 API 的内容安全策略，最多 10 个，不得重复。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveWordRoute")]
        public AIGWSensitiveWordRoute SensitiveWordRoute{ get; set; }

        /// <summary>
        /// <p>请求优先级调度配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriorityScheduleConfig")]
        public AIGWPriorityScheduleConfig PriorityScheduleConfig{ get; set; }

        /// <summary>
        /// <p>按请求体顶层 model 字段选择模型 API 的入口路由配置。传入对象即启用，ModelNames 须为非空列表；不传表示不启用。仅用于 Chat 场景下受支持的 POST 路由：openai 协议的 /v1/chat/completions、/v1/responses，或 anthropic 协议的 /v1/messages。公有云要求网关版本不低于 3.9.8，TCS 要求不低于 3.9.6。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNameRoute")]
        public AIGWModelNameRoute ModelNameRoute{ get; set; }

        /// <summary>
        /// <p>单模型 API 的顶层标准模型名称。仅当 ListModelServiceId 包含一个模型服务且未配置 ModelServiceRoute 时可设置；多模型场景应在对应路由或降级条目中配置。仅对应 TIONE 模型服务时可配置。非空值最长 256 字节，支持中文、英文、数字、下划线和短横线，须以中文、英文或数字开头。同一网关内不同模型 API 不得使用相同的标准模型名称；同一模型 API 内同一模型服务在多处配置时须保持一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardModelName")]
        public string StandardModelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "RequestProtocol", this.RequestProtocol);
            this.SetParamArraySimple(map, prefix + "ListModelServiceId.", this.ListModelServiceId);
            this.SetParamArrayObj(map, prefix + "RouteList.", this.RouteList);
            this.SetParamSimple(map, prefix + "BasePath", this.BasePath);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "ModelServiceRoute.", this.ModelServiceRoute);
            this.SetParamArrayObj(map, prefix + "MatchHeaders.", this.MatchHeaders);
            this.SetParamSimple(map, prefix + "EnableCrossServiceFallback", this.EnableCrossServiceFallback);
            this.SetParamObj(map, prefix + "CrossServiceFallbackConfig.", this.CrossServiceFallbackConfig);
            this.SetParamObj(map, prefix + "TagFilter.", this.TagFilter);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamObj(map, prefix + "MaxDocumentsConfig.", this.MaxDocumentsConfig);
            this.SetParamObj(map, prefix + "SensitiveWordRoute.", this.SensitiveWordRoute);
            this.SetParamObj(map, prefix + "PriorityScheduleConfig.", this.PriorityScheduleConfig);
            this.SetParamObj(map, prefix + "ModelNameRoute.", this.ModelNameRoute);
            this.SetParamSimple(map, prefix + "StandardModelName", this.StandardModelName);
        }
    }
}

