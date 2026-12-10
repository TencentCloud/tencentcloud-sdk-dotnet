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

    public class CreateModelRouterRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型路由类型</p><p>枚举值：</p><ul><li>Shared： 共享型</li><li>Enterprise： 企业级</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterType")]
        public string ModelRouterType{ get; set; }

        /// <summary>
        /// <p>关联的积分预算ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BudgetId")]
        public string BudgetId{ get; set; }

        /// <summary>
        /// <p>证书ID</p><p>入参限制：当Scheme为HTTPS时，该参数必传</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// <p>集群信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterInfo")]
        public ClusterInfoInput ClusterInfo{ get; set; }

        /// <summary>
        /// <p>模型路由实例名称</p><p>默认值：-</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterName")]
        public string ModelRouterName{ get; set; }

        /// <summary>
        /// <p>网络类型</p><p>枚举值：</p><ul><li>Internet： 公网</li><li>Intranet： 内网</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkType")]
        public string NetworkType{ get; set; }

        /// <summary>
        /// <p>模型路由的监听端口</p><p>取值范围：[1, 65535]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public ulong? Port{ get; set; }

        /// <summary>
        /// <p>限速配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitConfig")]
        public RateLimitConfigForModelRouter RateLimitConfig{ get; set; }

        /// <summary>
        /// <p>路由配置</p><p>新创建实例时，默认会开启粘连路由</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouterSetting")]
        public RouterSettingWithoutFallBack RouterSetting{ get; set; }

        /// <summary>
        /// <p>模型路由实例的网络协议</p><p>枚举值：</p><ul><li>HTTP： HTTP协议</li><li>HTTPS： HTTPS协议</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schema")]
        public string Schema{ get; set; }

        /// <summary>
        /// <p>模型路由实例所属子网的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>模型路由实例所属VPC的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>模型路由实例计费信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterBillingConfig")]
        public ModelRouterBillingConfigInput ModelRouterBillingConfig{ get; set; }

        /// <summary>
        /// <p>客户端Token，用于保证请求的幂等性。  从您的客户端生成一个参数值，确保不同请求间该参数值唯一。ClientToken只支持ASCII字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientToken")]
        public string ClientToken{ get; set; }

        /// <summary>
        /// <p>弹性公网IP的ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EipAddressId")]
        public string EipAddressId{ get; set; }

        /// <summary>
        /// <p>单位</p><p>取值范围：[1, 2048]</p><p>单位：Mbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public ulong? Bandwidth{ get; set; }

        /// <summary>
        /// <p>Embedding 调度配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmbeddingConfig")]
        public EmbeddingConfig EmbeddingConfig{ get; set; }

        /// <summary>
        /// <p>Video 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoConfig")]
        public VideoConfig VideoConfig{ get; set; }

        /// <summary>
        /// <p>Rerank 调度配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RerankConfig")]
        public RerankConfig RerankConfig{ get; set; }

        /// <summary>
        /// <p>Decisions 调度配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DecisionsConfig")]
        public DecisionsConfig DecisionsConfig{ get; set; }

        /// <summary>
        /// <p>Images 生图配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageConfig")]
        public ImageConfig ImageConfig{ get; set; }

        /// <summary>
        /// <p>可选的 Realtime 路由配置，提供此参数时预置 realtime 能力的路由策略。</p><p>支持 SimpleShuffle、LeastBusy、CostBasedRouting；省略配置子字段时默认 RoutingStrategy=SimpleShuffle、NumRetries=2。配置及子字段不接受 null。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealtimeConfig")]
        public RealtimeConfig RealtimeConfig{ get; set; }

        /// <summary>
        /// <p>推理时限，单位秒，取值 1～900，不传默认 300</p><p>取值范围：[30, 900]</p><p>默认值：300</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferenceTimeoutSeconds")]
        public long? InferenceTimeoutSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelRouterType", this.ModelRouterType);
            this.SetParamSimple(map, prefix + "BudgetId", this.BudgetId);
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamObj(map, prefix + "ClusterInfo.", this.ClusterInfo);
            this.SetParamSimple(map, prefix + "ModelRouterName", this.ModelRouterName);
            this.SetParamSimple(map, prefix + "NetworkType", this.NetworkType);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamObj(map, prefix + "RateLimitConfig.", this.RateLimitConfig);
            this.SetParamObj(map, prefix + "RouterSetting.", this.RouterSetting);
            this.SetParamSimple(map, prefix + "Schema", this.Schema);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamObj(map, prefix + "ModelRouterBillingConfig.", this.ModelRouterBillingConfig);
            this.SetParamSimple(map, prefix + "ClientToken", this.ClientToken);
            this.SetParamSimple(map, prefix + "EipAddressId", this.EipAddressId);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamObj(map, prefix + "EmbeddingConfig.", this.EmbeddingConfig);
            this.SetParamObj(map, prefix + "VideoConfig.", this.VideoConfig);
            this.SetParamObj(map, prefix + "RerankConfig.", this.RerankConfig);
            this.SetParamObj(map, prefix + "DecisionsConfig.", this.DecisionsConfig);
            this.SetParamObj(map, prefix + "ImageConfig.", this.ImageConfig);
            this.SetParamObj(map, prefix + "RealtimeConfig.", this.RealtimeConfig);
            this.SetParamSimple(map, prefix + "InferenceTimeoutSeconds", this.InferenceTimeoutSeconds);
        }
    }
}

