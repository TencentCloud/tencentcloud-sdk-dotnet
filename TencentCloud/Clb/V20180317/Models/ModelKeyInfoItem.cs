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

    public class ModelKeyInfoItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>接入类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessType")]
        public string AccessType{ get; set; }

        /// <summary>
        /// <p>API Base URL</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiBase")]
        public string ApiBase{ get; set; }

        /// <summary>
        /// <p>多协议 API Base URL</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiBases")]
        public ApiBaseItem[] ApiBases{ get; set; }

        /// <summary>
        /// <p>模型创建时间（ISO 8601）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>自定义host header</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostHeader")]
        public string HostHeader{ get; set; }

        /// <summary>
        /// <p>Key 数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyCount")]
        public long? KeyCount{ get; set; }

        /// <summary>
        /// <p>Key 详情列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keys")]
        public KeyDetailItem[] Keys{ get; set; }

        /// <summary>
        /// <p>model信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIdsWithAlias")]
        public ServiceProviderModelItem[] ModelIdsWithAlias{ get; set; }

        /// <summary>
        /// <p>模型供应商</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelProvider")]
        public string ModelProvider{ get; set; }

        /// <summary>
        /// <p>模型协议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// <p>内部通信占用IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceIps")]
        public string[] ServiceIps{ get; set; }

        /// <summary>
        /// <p>服务提供商ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProviderId")]
        public string ServiceProviderId{ get; set; }

        /// <summary>
        /// <p>服务提供商自定义名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceProviderName")]
        public string ServiceProviderName{ get; set; }

        /// <summary>
        /// <p>模型状态</p><p>枚举值：</p><ul><li>Active： 运行中</li><li>Provisioning： 创建中</li><li>Configuring： 变配中</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>子网 ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>标签信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>是否校验上游SSL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifySSL")]
        public bool? VerifySSL{ get; set; }

        /// <summary>
        /// <p>VPC 实例 ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>健康检查配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckConfig")]
        public ServiceProviderHealthCheckConfigOutput HealthCheckConfig{ get; set; }

        /// <summary>
        /// <p>私网管道 ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CMRPrivateNetworkTunnelId")]
        public string CMRPrivateNetworkTunnelId{ get; set; }

        /// <summary>
        /// <p>私网管道名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CMRPrivateNetworkTunnelName")]
        public string CMRPrivateNetworkTunnelName{ get; set; }

        /// <summary>
        /// <p>健康检查配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthCheckConfigs")]
        public ServiceProviderHealthCheckConfigItemOutput[] HealthCheckConfigs{ get; set; }

        /// <summary>
        /// <p>模型输出模态</p><p>枚举值：</p><ul><li>chat： 文本</li><li>embedding： 向量</li><li>video： 视频</li><li>rerank： 重排序</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capability")]
        public string Capability{ get; set; }

        /// <summary>
        /// <p>请求后缀</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointPath")]
        public string EndpointPath{ get; set; }

        /// <summary>
        /// <p>连接方式。Public表示沿用原有接入方式；IntranetAccess表示内网接入（Intranet Access）。用于实例列表展示及连接方式回显，存量接入返回Public。该字段与AccessType分别表示连接方式和接入类型。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionType")]
        public string ConnectionType{ get; set; }

        /// <summary>
        /// <p>内网接入站点，即CreateModel时选择的IntranetSite。仅ConnectionType=IntranetAccess时返回；Public接入及未保存站点的存量内网接入返回空。</p><p>按公共参数Language返回对应语言文案：zh-CN返回中文（如 国内站（广州）· 按量计费），其他返回英文（如 Mainland Account (Guangzhou) - Pay-as-you-go）。返回值可直接作为TestServiceProviderConnection / DescribeUpperModels 的IntranetSite入参。</p><ul><li>Mainland Account (Guangzhou) - Pay-as-you-go / 国内站（广州）· 按量计费：国内站账号，广州地域</li><li>Mainland Account (Singapore) - Pay-as-you-go / 国内站（新加坡）· 按量计费：国内站账号，新加坡地域</li><li>International Account (Guangzhou) - Pay-as-you-go / 国际站（广州）· 按量计费：国际站账号，广州地域</li><li>International Account (Singapore) - Pay-as-you-go / 国际站（新加坡）· 按量计费：国际站账号，新加坡地域</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetSite")]
        public string IntranetSite{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccessType", this.AccessType);
            this.SetParamSimple(map, prefix + "ApiBase", this.ApiBase);
            this.SetParamArrayObj(map, prefix + "ApiBases.", this.ApiBases);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "HostHeader", this.HostHeader);
            this.SetParamSimple(map, prefix + "KeyCount", this.KeyCount);
            this.SetParamArrayObj(map, prefix + "Keys.", this.Keys);
            this.SetParamArrayObj(map, prefix + "ModelIdsWithAlias.", this.ModelIdsWithAlias);
            this.SetParamSimple(map, prefix + "ModelProvider", this.ModelProvider);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamArraySimple(map, prefix + "ServiceIps.", this.ServiceIps);
            this.SetParamSimple(map, prefix + "ServiceProviderId", this.ServiceProviderId);
            this.SetParamSimple(map, prefix + "ServiceProviderName", this.ServiceProviderName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "VerifySSL", this.VerifySSL);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamObj(map, prefix + "HealthCheckConfig.", this.HealthCheckConfig);
            this.SetParamSimple(map, prefix + "CMRPrivateNetworkTunnelId", this.CMRPrivateNetworkTunnelId);
            this.SetParamSimple(map, prefix + "CMRPrivateNetworkTunnelName", this.CMRPrivateNetworkTunnelName);
            this.SetParamArrayObj(map, prefix + "HealthCheckConfigs.", this.HealthCheckConfigs);
            this.SetParamSimple(map, prefix + "Capability", this.Capability);
            this.SetParamSimple(map, prefix + "EndpointPath", this.EndpointPath);
            this.SetParamSimple(map, prefix + "ConnectionType", this.ConnectionType);
            this.SetParamSimple(map, prefix + "IntranetSite", this.IntranetSite);
        }
    }
}

