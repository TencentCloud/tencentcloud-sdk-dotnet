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

    public class ModifyCloudNativeAPIGatewayLLMModelAPIRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关 id。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>模型 API ID，全局唯一标识。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelAPIId")]
        public string ModelAPIId{ get; set; }

        /// <summary>
        /// <p>模型 API 名称，最长 60 字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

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
        /// <p>关联的模型服务 ID 列表，长度 1-10。修改模型服务路由时，须同时传入非空的 ListModelServiceId 和 ModelServiceRoute，两个字段也可同时省略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListModelServiceId")]
        public string[] ListModelServiceId{ get; set; }

        /// <summary>
        /// <p>多模型服务路由策略。AUTO 智能压缩通过 AutoRouteConfig.CompressionEnabled 控制；修改路由为整体替换，不传此开关视为关闭智能压缩。修改模型服务路由时，须同时传入 ModelServiceRoute 和非空的 ListModelServiceId，两个字段也可同时省略。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceRoute")]
        public CloudNativeAPIGatewayLLMModelServiceRoute ModelServiceRoute{ get; set; }

        /// <summary>
        /// <p>Header 路由匹配规则。当前仅支持 Operator=exact。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchHeaders")]
        public AIGWKVMatch[] MatchHeaders{ get; set; }

        /// <summary>
        /// <p>按请求体顶层 model 字段匹配模型 API 的全量最终态配置。要保留现值必须提交完整对象；省略或 null 表示清空。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNameRoute")]
        public AIGWModelNameRoute ModelNameRoute{ get; set; }

        /// <summary>
        /// <p>是否启用跨服务 Fallback。</p>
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
        /// <p>日志输出配置。需要网关版本 ≥ 3.9.4。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public AIGWLogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>AI 网关Rerank场景最大文档数限制配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDocumentsConfig")]
        public AIGWRerankMaxDocumentsConfig MaxDocumentsConfig{ get; set; }

        /// <summary>
        /// 敏感信息路由配置。PolicyIds 可选择已启用且生效范围覆盖本模型 API 的内容安全策略，最多 10 个，不得重复。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveWordRoute")]
        public AIGWSensitiveWordRoute SensitiveWordRoute{ get; set; }

        /// <summary>
        /// <p>请求优先级配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriorityScheduleConfig")]
        public AIGWPriorityScheduleConfig PriorityScheduleConfig{ get; set; }

        /// <summary>
        /// <p>单模型 API 的顶层标准模型名称。不传保留原值，传空字符串清空，传非空字符串设置新值；仅单模型场景可设置。已配置顶层标准模型名时，需先清空该字段再切换多模型路由。仅对应 TIONE 模型服务时可配置。非空值最长 256 字节，支持中文、英文、数字、下划线和短横线，须以中文、英文或数字开头。同一网关内不同模型 API 不得使用相同的标准模型名称；同一模型 API 内同一模型服务在多处配置时须保持一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardModelName")]
        public string StandardModelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "ModelAPIId", this.ModelAPIId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "BasePath", this.BasePath);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamArraySimple(map, prefix + "ListModelServiceId.", this.ListModelServiceId);
            this.SetParamObj(map, prefix + "ModelServiceRoute.", this.ModelServiceRoute);
            this.SetParamArrayObj(map, prefix + "MatchHeaders.", this.MatchHeaders);
            this.SetParamObj(map, prefix + "ModelNameRoute.", this.ModelNameRoute);
            this.SetParamSimple(map, prefix + "EnableCrossServiceFallback", this.EnableCrossServiceFallback);
            this.SetParamObj(map, prefix + "CrossServiceFallbackConfig.", this.CrossServiceFallbackConfig);
            this.SetParamObj(map, prefix + "TagFilter.", this.TagFilter);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamObj(map, prefix + "MaxDocumentsConfig.", this.MaxDocumentsConfig);
            this.SetParamObj(map, prefix + "SensitiveWordRoute.", this.SensitiveWordRoute);
            this.SetParamObj(map, prefix + "PriorityScheduleConfig.", this.PriorityScheduleConfig);
            this.SetParamSimple(map, prefix + "StandardModelName", this.StandardModelName);
        }
    }
}

