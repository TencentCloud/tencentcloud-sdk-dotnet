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

    public class CloudNativeAPIGatewayLLMModelAPI : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型 API ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>修改时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>AI 网关 LLM 模型 API 的唯一标识名称，格式规则：2-50 字符，支持英文、数字、下划线。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>选择业务场景,xa0 选项：Chat（聊天）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// <p>业务场景对应的请求协议，选项：OpenAI（目前只支持 OpenAI）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestProtocol")]
        public string RequestProtocol{ get; set; }

        /// <summary>
        /// <p>路由列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteList")]
        public DefaultKongRoute[] RouteList{ get; set; }

        /// <summary>
        /// <p>为API设置统一的前缀，格式：以/开头，支持字母、数字、短横线。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasePath")]
        public string BasePath{ get; set; }

        /// <summary>
        /// <p>路径简化，<br>启用时：客户端请求路径 → 移除Base Path → 后端接收简洁路径<br>禁用时：客户端请求路径 → 完整传递给后端。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StripPath")]
        public bool? StripPath{ get; set; }

        /// <summary>
        /// <p>模型 API 的相关描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>模型服务Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceId")]
        public string ModelServiceId{ get; set; }

        /// <summary>
        /// <p>模型服务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceName")]
        public string ModelServiceName{ get; set; }

        /// <summary>
        /// <p>模型服务路由策略（是指如何路由到模型服务）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceRoute")]
        public CloudNativeAPIGatewayLLMModelServiceRoute ModelServiceRoute{ get; set; }

        /// <summary>
        /// <p>HTTP 请求头匹配规则，用于按请求头路由到不同模型服务。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchHeaders")]
        public AIGWKVMatch[] MatchHeaders{ get; set; }

        /// <summary>
        /// <p>是否开启跨服务fallback</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableCrossServiceFallback")]
        public bool? EnableCrossServiceFallback{ get; set; }

        /// <summary>
        /// <p>跨服务fallback配置详情</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossServiceFallbackConfig")]
        public AIGWCrossServiceFallbackConfig CrossServiceFallbackConfig{ get; set; }

        /// <summary>
        /// <p>是否展示模型API</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DescribeCloudNativeAPIGatewayLLMModelAPI")]
        public bool? DescribeCloudNativeAPIGatewayLLMModelAPI{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagFilter")]
        public AIGWTagFilter TagFilter{ get; set; }

        /// <summary>
        /// <p>日志显示相关开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogConfig")]
        public AIGWLogConfig LogConfig{ get; set; }

        /// <summary>
        /// <p>日志脱敏规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDesensitizeConfig")]
        public AIGWLogDesensitizeConfig LogDesensitizeConfig{ get; set; }

        /// <summary>
        /// <p>转发脱敏规则</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForwardDesensitizeConfig")]
        public AIGWForwardDesensitizeConfig ForwardDesensitizeConfig{ get; set; }

        /// <summary>
        /// <p>rerank documents 上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxDocumentsConfig")]
        public AIGWRerankMaxDocumentsConfig MaxDocumentsConfig{ get; set; }

        /// <summary>
        /// <p>敏感词路由配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveWordRoute")]
        public AIGWSensitiveWordRoute SensitiveWordRoute{ get; set; }

        /// <summary>
        /// <p>消费者组模型范围</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerGroupModelScopes")]
        public AIGWAuthModelScopeItem[] ConsumerGroupModelScopes{ get; set; }

        /// <summary>
        /// <p>消费者继承的模型范围</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerInheritModelScope")]
        public AIGWConsumerModelScope ConsumerInheritModelScope{ get; set; }

        /// <summary>
        /// <p>消费者模型范围</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumerDirectModelScopes")]
        public AIGWAuthModelScopeItem[] ConsumerDirectModelScopes{ get; set; }

        /// <summary>
        /// <p>消费者密钥模型范围</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKeyModelScopes")]
        public AIGWAuthModelScopeItem[] SecretKeyModelScopes{ get; set; }

        /// <summary>
        /// <p>请求优先级配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriorityScheduleConfig")]
        public AIGWPriorityScheduleConfig PriorityScheduleConfig{ get; set; }

        /// <summary>
        /// <p>模型API是否支持Playground调试</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlaygroundAvailable")]
        public bool? PlaygroundAvailable{ get; set; }

        /// <summary>
        /// <p>模型 API 当前配置的入口模型名路由规则，根据请求体顶层 model 字段匹配 ModelNames 中的名称或别名；未配置时不启用该入口路由规则。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelNameRoute")]
        public AIGWModelNameRoute ModelNameRoute{ get; set; }

        /// <summary>
        /// <p>单模型 API 当前配置的顶层标准模型名称，仅适用于其关联的 TIONE 模型服务；为空表示未配置。多模型场景的标准模型名称在各路由或降级条目中返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandardModelName")]
        public string StandardModelName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "RequestProtocol", this.RequestProtocol);
            this.SetParamArrayObj(map, prefix + "RouteList.", this.RouteList);
            this.SetParamSimple(map, prefix + "BasePath", this.BasePath);
            this.SetParamSimple(map, prefix + "StripPath", this.StripPath);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "ModelServiceId", this.ModelServiceId);
            this.SetParamSimple(map, prefix + "ModelServiceName", this.ModelServiceName);
            this.SetParamObj(map, prefix + "ModelServiceRoute.", this.ModelServiceRoute);
            this.SetParamArrayObj(map, prefix + "MatchHeaders.", this.MatchHeaders);
            this.SetParamSimple(map, prefix + "EnableCrossServiceFallback", this.EnableCrossServiceFallback);
            this.SetParamObj(map, prefix + "CrossServiceFallbackConfig.", this.CrossServiceFallbackConfig);
            this.SetParamSimple(map, prefix + "DescribeCloudNativeAPIGatewayLLMModelAPI", this.DescribeCloudNativeAPIGatewayLLMModelAPI);
            this.SetParamObj(map, prefix + "TagFilter.", this.TagFilter);
            this.SetParamObj(map, prefix + "LogConfig.", this.LogConfig);
            this.SetParamObj(map, prefix + "LogDesensitizeConfig.", this.LogDesensitizeConfig);
            this.SetParamObj(map, prefix + "ForwardDesensitizeConfig.", this.ForwardDesensitizeConfig);
            this.SetParamObj(map, prefix + "MaxDocumentsConfig.", this.MaxDocumentsConfig);
            this.SetParamObj(map, prefix + "SensitiveWordRoute.", this.SensitiveWordRoute);
            this.SetParamArrayObj(map, prefix + "ConsumerGroupModelScopes.", this.ConsumerGroupModelScopes);
            this.SetParamObj(map, prefix + "ConsumerInheritModelScope.", this.ConsumerInheritModelScope);
            this.SetParamArrayObj(map, prefix + "ConsumerDirectModelScopes.", this.ConsumerDirectModelScopes);
            this.SetParamArrayObj(map, prefix + "SecretKeyModelScopes.", this.SecretKeyModelScopes);
            this.SetParamObj(map, prefix + "PriorityScheduleConfig.", this.PriorityScheduleConfig);
            this.SetParamSimple(map, prefix + "PlaygroundAvailable", this.PlaygroundAvailable);
            this.SetParamObj(map, prefix + "ModelNameRoute.", this.ModelNameRoute);
            this.SetParamSimple(map, prefix + "StandardModelName", this.StandardModelName);
        }
    }
}

