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

    public class CreateModelRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>接入类型：PublicBYOK/PublicCustom/PrivateCustom</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public string AccessType{ get; set; }

        /// <summary>
        /// <p>模型提供商</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProvider")]
        public string ModelProvider{ get; set; }

        /// <summary>
        /// <p>通用模型标识列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIds")]
        public ModelItem[] ModelIds{ get; set; }

        /// <summary>
        /// <p>Key 列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keys")]
        public KeyItem[] Keys{ get; set; }

        /// <summary>
        /// <p>BYOK ID(在自定义模型时在部署网络后必须填写)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProviderId")]
        public string ServiceProviderId{ get; set; }

        /// <summary>
        /// <p>服务供应商(创建BYOK自定义名称)。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProviderName")]
        public string ServiceProviderName{ get; set; }

        /// <summary>
        /// <p>模型协议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>API Base URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiBase")]
        public string ApiBase{ get; set; }

        /// <summary>
        /// <p>多协议 Api Base URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiBases")]
        public ApiBaseItem[] ApiBases{ get; set; }

        /// <summary>
        /// <p>VPC ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>子网 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>转发请求时添加的Host请求头</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostHeader")]
        public string HostHeader{ get; set; }

        /// <summary>
        /// <p>标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>是否校验服务提供商的SSL证书</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifySSL")]
        public bool? VerifySSL{ get; set; }

        /// <summary>
        /// <p>健康检查配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckConfig")]
        public ServiceProviderHealthCheckConfigInput HealthCheckConfig{ get; set; }

        /// <summary>
        /// <p>私网管道 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CMRPrivateNetworkTunnelId")]
        public string CMRPrivateNetworkTunnelId{ get; set; }

        /// <summary>
        /// <p>健康检查配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckConfigs")]
        public ServiceProviderHealthCheckConfigItemInput[] HealthCheckConfigs{ get; set; }

        /// <summary>
        /// <p>模型输出模态</p><p>枚举值：</p><ul><li>chat： 文本</li><li>embedding： 向量</li><li>video： 视频</li><li>rerank： 重排序</li><li>realtime： 实时语音</li></ul><p>realtime 使用单端点接入，必须提供 ApiBase 和 EndpointPath；EndpointPath 以 / 开头且不超过 64 字符。不支持 ApiBases、InputModalities、HealthCheckMaxTokens 或 HealthCheckProtocol。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capability")]
        public string Capability{ get; set; }

        /// <summary>
        /// <p>请求后缀</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointPath")]
        public string EndpointPath{ get; set; }

        /// <summary>
        /// <p>连接方式。可选值：Public（沿用原有接入方式）、IntranetAccess（内网接入 / Intranet Access）。内网接入当前仅适用于TokenHub按量服务，不支持Token Plan。内网地址及文本请求路径由平台确定，不传ApiBase、HostHeader、VerifySSL或私网管道参数。</p><p>不传默认Public。AccessType继续按原接入类型填写，内网接入使用PublicCustom；内网文本不传ApiBases或EndpointPath。IntranetAccess时必须同时传IntranetSite。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionType")]
        public string ConnectionType{ get; set; }

        /// <summary>
        /// <p>内网接入站点，用于标识用户选择的账号站点及地域。仅ConnectionType=IntranetAccess时必填；ConnectionType=Public时不允许传入。</p><p>支持中英文输入，取值须与下列文案之一完全一致（英文 / 中文等价）：</p><ul><li>Mainland Account (Guangzhou) - Pay-as-you-go / 国内站（广州）· 按量计费：国内站账号，广州地域</li><li>Mainland Account (Singapore) - Pay-as-you-go / 国内站（新加坡）· 按量计费：国内站账号，新加坡地域</li><li>International Account (Guangzhou) - Pay-as-you-go / 国际站（广州）· 按量计费：国际站账号，广州地域</li><li>International Account (Singapore) - Pay-as-you-go / 国际站（新加坡）· 按量计费：国际站账号，新加坡地域</li></ul><p>服务端将中英文输入统一映射为同一站点及地域，并据此确定内网目标；不再按主账号站点或模型路由实例地域推断。取值不在上述范围内，或该站点地域未配置内网目标时，返回InvalidParameter。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetSite")]
        public string IntranetSite{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "ModelProvider", this.ModelProvider);
            this.SetParamArrayObj(map, prefix + "ModelIds.", this.ModelIds);
            this.SetParamArrayObj(map, prefix + "Keys.", this.Keys);
            this.SetParamSimple(map, prefix + "ServiceProviderId", this.ServiceProviderId);
            this.SetParamSimple(map, prefix + "ServiceProviderName", this.ServiceProviderName);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "ApiBase", this.ApiBase);
            this.SetParamArrayObj(map, prefix + "ApiBases.", this.ApiBases);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "HostHeader", this.HostHeader);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "VerifySSL", this.VerifySSL);
            this.SetParamObj(map, prefix + "HealthCheckConfig.", this.HealthCheckConfig);
            this.SetParamSimple(map, prefix + "CMRPrivateNetworkTunnelId", this.CMRPrivateNetworkTunnelId);
            this.SetParamArrayObj(map, prefix + "HealthCheckConfigs.", this.HealthCheckConfigs);
            this.SetParamSimple(map, prefix + "Capability", this.Capability);
            this.SetParamSimple(map, prefix + "EndpointPath", this.EndpointPath);
            this.SetParamSimple(map, prefix + "ConnectionType", this.ConnectionType);
            this.SetParamSimple(map, prefix + "IntranetSite", this.IntranetSite);
        }
    }
}

