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

    public class TestModelInputModalitiesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>待探测的模型（原始模型名称）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>待探测的API Key（明文）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderKey")]
        public string ProviderKey{ get; set; }

        /// <summary>
        /// <p>已创建的BYOK API Key ID（与ProviderKey二选一传入）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderKeyId")]
        public string ProviderKeyId{ get; set; }

        /// <summary>
        /// <p>BYOK类型，当ProviderKey传入时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public string AccessType{ get; set; }

        /// <summary>
        /// <p>模型厂商协议，当ProviderKey传入时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProtocol")]
        public string ModelProtocol{ get; set; }

        /// <summary>
        /// <p>模型的厂商</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProvider")]
        public string ModelProvider{ get; set; }

        /// <summary>
        /// <p>自定义ApiBase，当ProviderKey传入且AccessType且PrivateCustom/PublicCustom时必填</p><p>ConnectionType为IntranetAccess时省略，由平台确定内网地址，传入将被拒绝。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiBase")]
        public string ApiBase{ get; set; }

        /// <summary>
        /// <p>请求携带的Host头部，当AccessType为PrivateCustom时生效</p><p>ConnectionType为IntranetAccess时省略，传入将被拒绝。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostHeader")]
        public string HostHeader{ get; set; }

        /// <summary>
        /// <p>BYOK实例ID，当AccessType为PrivateCustom时生效，ProviderKey传入时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProviderId")]
        public string ServiceProviderId{ get; set; }

        /// <summary>
        /// <p>是否校验服务提供商的SSL证书</p><p>PublicBYOK时为True且禁止传入；若传入VerifySSL，则优先同步入参逻辑；若传入了ServiceProviderId则同步已创建的Byok实例该Model的逻辑；否则PublicCustom模式下为True，PrivateCustom模式下为False。</p><p>ConnectionType为IntranetAccess时省略，传入将被拒绝。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifySSL")]
        public bool? VerifySSL{ get; set; }

        /// <summary>
        /// <p>健康检查协议</p><p>枚举值：</p><ul><li>chat： 表示/chat/completion协议</li><li>messages： 表示/v1/messages协议</li><li>responses： 表示/responses协议</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckProtocol")]
        public string HealthCheckProtocol{ get; set; }

        /// <summary>
        /// <p>CMR私网管道ID</p><p>ConnectionType为IntranetAccess时省略，传入将被拒绝。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CMRPrivateNetworkTunnelId")]
        public string CMRPrivateNetworkTunnelId{ get; set; }

        /// <summary>
        /// <p>连接方式。可选值：Public（沿用原有接入方式）、IntranetAccess（内网接入 / Intranet Access）。内网接入当前仅适用于TokenHub按量服务的生文模型，不支持Token Plan。内网地址及请求路径由平台确定，不传ApiBase、HostHeader、VerifySSL或私网管道参数。</p><p>通过ProviderKeyId或ServiceProviderId读取已有接入时，不传则使用已保存的连接方式，显式传入必须与实例一致；其他情况不传默认Public。创建前内网探测须提供AccessType=PublicCustom、ModelProvider=tokenhub、ModelProtocol（如tokenhub-chat）、ProviderKey、Model及IntranetSite。</p><p>内网接入的探测协议取实例协议，显式传入的HealthCheckProtocol必须一致。内网接入的探测结果仅随本次响应返回，不更新模型已记录的多模态能力。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionType")]
        public string ConnectionType{ get; set; }

        /// <summary>
        /// <p>内网接入站点，标识用户选择的账号站点及地域，取值与CreateModel的IntranetSite一致。仅ConnectionType=IntranetAccess时有效；Public时不允许传入。</p><p>支持中英文输入，取值须与下列文案之一完全一致（英文 / 中文等价）：</p><ul><li>Mainland Account (Guangzhou) - Pay-as-you-go / 国内站（广州）· 按量计费：国内站账号，广州地域</li><li>Mainland Account (Singapore) - Pay-as-you-go / 国内站（新加坡）· 按量计费：国内站账号，新加坡地域</li><li>International Account (Guangzhou) - Pay-as-you-go / 国际站（广州）· 按量计费：国际站账号，广州地域</li><li>International Account (Singapore) - Pay-as-you-go / 国际站（新加坡）· 按量计费：国际站账号，新加坡地域</li></ul><p>创建前测试/查询内网时必填，服务端按该站点地域确定内网目标，不再按主账号站点及公共参数Region推断，以保证测试目标与CreateModel最终创建的目标一致。通过ProviderKeyId或ServiceProviderId读取已有内网接入时可不传，使用实例已保存的站点；显式传入必须与实例一致。取值不在上述范围内或该站点地域未配置内网目标时返回InvalidParameter。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetSite")]
        public string IntranetSite{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "ProviderKey", this.ProviderKey);
            this.SetParamSimple(map, prefix + "ProviderKeyId", this.ProviderKeyId);
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "ModelProtocol", this.ModelProtocol);
            this.SetParamSimple(map, prefix + "ModelProvider", this.ModelProvider);
            this.SetParamSimple(map, prefix + "ApiBase", this.ApiBase);
            this.SetParamSimple(map, prefix + "HostHeader", this.HostHeader);
            this.SetParamSimple(map, prefix + "ServiceProviderId", this.ServiceProviderId);
            this.SetParamSimple(map, prefix + "VerifySSL", this.VerifySSL);
            this.SetParamSimple(map, prefix + "HealthCheckProtocol", this.HealthCheckProtocol);
            this.SetParamSimple(map, prefix + "CMRPrivateNetworkTunnelId", this.CMRPrivateNetworkTunnelId);
            this.SetParamSimple(map, prefix + "ConnectionType", this.ConnectionType);
            this.SetParamSimple(map, prefix + "IntranetSite", this.IntranetSite);
        }
    }
}

