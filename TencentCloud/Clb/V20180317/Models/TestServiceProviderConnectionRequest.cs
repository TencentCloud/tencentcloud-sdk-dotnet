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

    public class TestServiceProviderConnectionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>需要探测的模型列表</p><p>入参限制：上限为20个模型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Models")]
        public string[] Models{ get; set; }

        /// <summary>
        /// <p>需要探测的Key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderKey")]
        public string ProviderKey{ get; set; }

        /// <summary>
        /// <p>需要探测的KeyId，和ProviderKey二者传一个即可</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderKeyId")]
        public string ProviderKeyId{ get; set; }

        /// <summary>
        /// <p>BYOK类型，当ProviderKey存在时必传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public string AccessType{ get; set; }

        /// <summary>
        /// <p>模型的厂商</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProvider")]
        public string ModelProvider{ get; set; }

        /// <summary>
        /// <p>模型厂商协议，当ProviderKey存在时必传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProtocol")]
        public string ModelProtocol{ get; set; }

        /// <summary>
        /// <p>BYOK类型，当AccessType为PublicCustom时生效</p><p>ConnectionType为IntranetAccess时不传，由平台确定内网地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiBase")]
        public string ApiBase{ get; set; }

        /// <summary>
        /// <p>请求携带的Host头部，当AccessType为PrivateCustom时生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostHeader")]
        public string HostHeader{ get; set; }

        /// <summary>
        /// <p>BYOK的ID，当AccessType为PrivateCustom时生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProviderId")]
        public string ServiceProviderId{ get; set; }

        /// <summary>
        /// <p>是否校验服务提供商的SSL证书</p><p>默认值：AccessType取值为：</p><ul><li>PublicBYOK时，该参数无效；</li><li>PublicCustom时，该参数默认为true；</li><li>PrivateCustom时，该参数默认为false；</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifySSL")]
        public bool? VerifySSL{ get; set; }

        /// <summary>
        /// <p>健康检查协议</p><p>枚举值：</p><ul><li>chat： 表示/chat/completion协议</li><li>messages： 表示/v1/messages协议</li><li>responses： 表示/responses协议</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckProtocol")]
        public string HealthCheckProtocol{ get; set; }

        /// <summary>
        /// <p>    CMR 私网管道ID </p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CMRPrivateNetworkTunnelId")]
        public string CMRPrivateNetworkTunnelId{ get; set; }

        /// <summary>
        /// <p>对应模型的能力</p><p>枚举值：</p><ul><li>chat： 生文能力</li><li>embedding： 向量能力</li><li>rerank： 重排序能力</li><li>video： 生视频能力</li><li>realtime： 实时语音能力</li></ul><p>realtime 使用 ApiBase 与 EndpointPath 单端点配置，EndpointPath 必填，不支持 HealthCheckProtocol。默认采用 Model 健康检查，也可采用 Service 方式。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capability")]
        public string Capability{ get; set; }

        /// <summary>
        /// <p>端点路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointPath")]
        public string EndpointPath{ get; set; }

        /// <summary>
        /// <p>健康检查方式</p><p>枚举值：</p><ul><li>Service： 探测服务可用性</li><li>Model： 探测模型可用性</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckMethod")]
        public string HealthCheckMethod{ get; set; }

        /// <summary>
        /// <p>健康检查路径。仅HealthCheckMethod为Service时生效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckPath")]
        public string HealthCheckPath{ get; set; }

        /// <summary>
        /// <p>连接方式。可选值：Public（沿用原有接入方式）、IntranetAccess（内网接入 / Intranet Access）。内网接入当前仅适用于TokenHub按量服务，不支持Token Plan。内网地址及文本请求路径由平台确定，不传ApiBase、HostHeader、VerifySSL或私网管道参数。</p><p>通过ProviderKeyId读取已有接入时，不传则使用已保存的连接方式，显式传入必须与实例一致；其他情况不传默认Public。创建前内网测试须提供ModelProvider=tokenhub、ModelProtocol=tokenhub、ProviderKey、Models及IntranetSite；文本协议通过已有HealthCheckProtocol选择，无需填写EndpointPath。Service探测路径由平台确定，无需填写HealthCheckPath。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionType")]
        public string ConnectionType{ get; set; }

        /// <summary>
        /// <p>内网接入站点，标识用户选择的账号站点及地域，取值与CreateModel的IntranetSite一致。仅ConnectionType=IntranetAccess时有效；Public时不允许传入。</p><p>支持中英文输入，取值须与下列文案之一完全一致（英文 / 中文等价）：</p><ul><li>Mainland Account (Guangzhou) - Pay-as-you-go / 国内站（广州）· 按量计费：国内站账号，广州地域</li><li>Mainland Account (Singapore) - Pay-as-you-go / 国内站（新加坡）· 按量计费：国内站账号，新加坡地域</li><li>International Account (Guangzhou) - Pay-as-you-go / 国际站（广州）· 按量计费：国际站账号，广州地域</li><li>International Account (Singapore) - Pay-as-you-go / 国际站（新加坡）· 按量计费：国际站账号，新加坡地域</li></ul><p>创建前测试/查询内网时必填，服务端按该站点地域确定内网目标，不再按主账号站点及公共参数Region推断，以保证测试目标与CreateModel最终创建的目标一致。通过ServiceProviderId或ProviderKeyId读取已有内网接入时可不传，使用实例已保存的站点；显式传入必须与实例一致。取值不在上述范围内或该站点地域未配置内网目标时返回InvalidParameter。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetSite")]
        public string IntranetSite{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Models.", this.Models);
            this.SetParamSimple(map, prefix + "ProviderKey", this.ProviderKey);
            this.SetParamSimple(map, prefix + "ProviderKeyId", this.ProviderKeyId);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "ModelProvider", this.ModelProvider);
            this.SetParamSimple(map, prefix + "ModelProtocol", this.ModelProtocol);
            this.SetParamSimple(map, prefix + "ApiBase", this.ApiBase);
            this.SetParamSimple(map, prefix + "HostHeader", this.HostHeader);
            this.SetParamSimple(map, prefix + "ServiceProviderId", this.ServiceProviderId);
            this.SetParamSimple(map, prefix + "VerifySSL", this.VerifySSL);
            this.SetParamSimple(map, prefix + "HealthCheckProtocol", this.HealthCheckProtocol);
            this.SetParamSimple(map, prefix + "CMRPrivateNetworkTunnelId", this.CMRPrivateNetworkTunnelId);
            this.SetParamSimple(map, prefix + "Capability", this.Capability);
            this.SetParamSimple(map, prefix + "EndpointPath", this.EndpointPath);
            this.SetParamSimple(map, prefix + "HealthCheckMethod", this.HealthCheckMethod);
            this.SetParamSimple(map, prefix + "HealthCheckPath", this.HealthCheckPath);
            this.SetParamSimple(map, prefix + "ConnectionType", this.ConnectionType);
            this.SetParamSimple(map, prefix + "IntranetSite", this.IntranetSite);
        }
    }
}

