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

namespace TencentCloud.Apis.V20240801.Models
{
    using System.Collections.Generic;

    public class CreateModelServiceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceID")]
        public string InstanceID{ get; set; }

        /// <summary>
        /// <p>模型服务名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>访问路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PubPath")]
        public string PubPath{ get; set; }

        /// <summary>
        /// <p>模型ID列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetModels")]
        public TargetModelDTO[] TargetModels{ get; set; }

        /// <summary>
        /// <p>路径匹配类型: prefix 前缀匹配(不送默认); absolute 绝对匹配; regex正则匹配;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathMatchType")]
        public string PathMatchType{ get; set; }

        /// <summary>
        /// <p>是否开启限流</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeLimitConfigStatus")]
        [System.Obsolete]
        public bool? InvokeLimitConfigStatus{ get; set; }

        /// <summary>
        /// <p>限流配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InvokeLimitConfig")]
        [System.Obsolete]
        public InvokeLimitConfigDTO InvokeLimitConfig{ get; set; }

        /// <summary>
        /// <p>是否开启token控制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenLimitStatus")]
        [System.Obsolete]
        public bool? TokenLimitStatus{ get; set; }

        /// <summary>
        /// <p>token控制</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenLimitConfig")]
        [System.Obsolete]
        public TokenLimitConfigDTO TokenLimitConfig{ get; set; }

        /// <summary>
        /// <p>是否开启内容安全</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TmsStatus")]
        public bool? TmsStatus{ get; set; }

        /// <summary>
        /// <p>内容安全配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TmsConfig")]
        public TmsConfigDTO TmsConfig{ get; set; }

        /// <summary>
        /// <p>是否开启IP白名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpWhiteStatus")]
        public bool? IpWhiteStatus{ get; set; }

        /// <summary>
        /// <p>IP白名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpWhiteList")]
        public string[] IpWhiteList{ get; set; }

        /// <summary>
        /// <p>IP黑名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpBlackList")]
        public string[] IpBlackList{ get; set; }

        /// <summary>
        /// <p>插件配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PluginConfigs")]
        public PluginConfigDTO[] PluginConfigs{ get; set; }

        /// <summary>
        /// <p>超时配置，秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public long? Timeout{ get; set; }

        /// <summary>
        /// <p>是否开启提示词安全检测</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromptModerateStatus")]
        public bool? PromptModerateStatus{ get; set; }

        /// <summary>
        /// <p>提示词安全检测配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PromptModerateConfig")]
        public PromptModerateConfigDTO PromptModerateConfig{ get; set; }

        /// <summary>
        /// <p>是否开启敏感数据检测</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveDataCheckStatus")]
        public bool? SensitiveDataCheckStatus{ get; set; }

        /// <summary>
        /// <p>敏感数据检测配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SensitiveDataCheckConfig")]
        public SensitiveDataCheckConfigDTO SensitiveDataCheckConfig{ get; set; }

        /// <summary>
        /// <p>负载方式</p><p>枚举值：</p><ul><li>random： 随机</li><li>consistentHash： 会话保持</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetSelect")]
        public string TargetSelect{ get; set; }

        /// <summary>
        /// <p>会话判断方式</p><p>枚举值：</p><ul><li>fromClientIP： 客户端IP</li><li>fromHeader： 通过header值</li><li>autoDetect： 自动探测</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FindHostKeyMethod")]
        public string FindHostKeyMethod{ get; set; }

        /// <summary>
        /// <p>会话判定方式为fromHeader时会话的header名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostKeyHeaderName")]
        public string HostKeyHeaderName{ get; set; }

        /// <summary>
        /// <p>是否启用Fallback模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FallbackStatus")]
        public bool? FallbackStatus{ get; set; }

        /// <summary>
        /// <p>Fallback模型配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FallbackModels")]
        public TargetModelDTO[] FallbackModels{ get; set; }

        /// <summary>
        /// <p>模型协议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProtocol")]
        public string ModelProtocol{ get; set; }

        /// <summary>
        /// <p>自定义模型协议配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RawCustomModelProtocolConfig")]
        public string RawCustomModelProtocolConfig{ get; set; }

        /// <summary>
        /// <p>路由策略</p><p>枚举值：</p><ul><li>weight： 权重</li><li>taskComplexity： 任务复杂度</li><li>tokenLength： token长度</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteStrategy")]
        public string RouteStrategy{ get; set; }

        /// <summary>
        /// <p>token长度路由策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TokenLengthRoute")]
        public TokenLengthRouteDTO[] TokenLengthRoute{ get; set; }

        /// <summary>
        /// <p>任务复杂度路由策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskComplexityRoute")]
        public TaskComplexityRouteDTO TaskComplexityRoute{ get; set; }

        /// <summary>
        /// <p>访问域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>访问协议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestProtocolType")]
        public string RequestProtocolType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceID", this.InstanceID);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "PubPath", this.PubPath);
            this.SetParamArrayObj(map, prefix + "TargetModels.", this.TargetModels);
            this.SetParamSimple(map, prefix + "PathMatchType", this.PathMatchType);
            this.SetParamSimple(map, prefix + "InvokeLimitConfigStatus", this.InvokeLimitConfigStatus);
            this.SetParamObj(map, prefix + "InvokeLimitConfig.", this.InvokeLimitConfig);
            this.SetParamSimple(map, prefix + "TokenLimitStatus", this.TokenLimitStatus);
            this.SetParamObj(map, prefix + "TokenLimitConfig.", this.TokenLimitConfig);
            this.SetParamSimple(map, prefix + "TmsStatus", this.TmsStatus);
            this.SetParamObj(map, prefix + "TmsConfig.", this.TmsConfig);
            this.SetParamSimple(map, prefix + "IpWhiteStatus", this.IpWhiteStatus);
            this.SetParamArraySimple(map, prefix + "IpWhiteList.", this.IpWhiteList);
            this.SetParamArraySimple(map, prefix + "IpBlackList.", this.IpBlackList);
            this.SetParamArrayObj(map, prefix + "PluginConfigs.", this.PluginConfigs);
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "PromptModerateStatus", this.PromptModerateStatus);
            this.SetParamObj(map, prefix + "PromptModerateConfig.", this.PromptModerateConfig);
            this.SetParamSimple(map, prefix + "SensitiveDataCheckStatus", this.SensitiveDataCheckStatus);
            this.SetParamObj(map, prefix + "SensitiveDataCheckConfig.", this.SensitiveDataCheckConfig);
            this.SetParamSimple(map, prefix + "TargetSelect", this.TargetSelect);
            this.SetParamSimple(map, prefix + "FindHostKeyMethod", this.FindHostKeyMethod);
            this.SetParamSimple(map, prefix + "HostKeyHeaderName", this.HostKeyHeaderName);
            this.SetParamSimple(map, prefix + "FallbackStatus", this.FallbackStatus);
            this.SetParamArrayObj(map, prefix + "FallbackModels.", this.FallbackModels);
            this.SetParamSimple(map, prefix + "ModelProtocol", this.ModelProtocol);
            this.SetParamSimple(map, prefix + "RawCustomModelProtocolConfig", this.RawCustomModelProtocolConfig);
            this.SetParamSimple(map, prefix + "RouteStrategy", this.RouteStrategy);
            this.SetParamArrayObj(map, prefix + "TokenLengthRoute.", this.TokenLengthRoute);
            this.SetParamObj(map, prefix + "TaskComplexityRoute.", this.TaskComplexityRoute);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "RequestProtocolType", this.RequestProtocolType);
        }
    }
}

