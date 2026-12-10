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

    public class ModifyModelRouterAttributesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型路由ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterId")]
        public string ModelRouterId{ get; set; }

        /// <summary>
        /// <p>新的 HTTPS 证书ID，用于替换实例 HTTPS 服务端点当前绑定的证书。常用于证书到期前的更换场景。</p><p>使用限制：</p><ul><li>仅企业型（Enterprise）且服务端点协议为 HTTPS 的实例支持修改证书。</li><li>证书须为 SSL 证书控制台中状态为“已签发”（可用）且未过期的服务器证书（SVR 类型）。可在 <a href="https://console.cloud.tencent.com/ssl">SSL 证书控制台</a> 查看证书ID。</li><li>替换后新证书立即生效，过程中不会中断业务流量。</li><li>若传入的证书与当前绑定的证书相同，接口直接返回成功，不做任何变更。</li></ul><p>不传则证书保持不变。可通过 <code>DescribeModelRouterDetail</code> 接口的 <code>ServiceEndPoints.CertId</code> 字段查询当前绑定的证书。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CertId")]
        public string CertId{ get; set; }

        /// <summary>
        /// <p>模型路由名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelRouterName")]
        public string ModelRouterName{ get; set; }

        /// <summary>
        /// <p>限速配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RateLimitConfig")]
        public RateLimitConfigForModelRouter RateLimitConfig{ get; set; }

        /// <summary>
        /// <p>路由配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouterSetting")]
        public RouterSettingWithFallBack RouterSetting{ get; set; }

        /// <summary>
        /// <p>带宽</p><p>取值范围：[1, 2048]</p><p>单位：Mbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public ulong? Bandwidth{ get; set; }

        /// <summary>
        /// <p>模型输出模态</p><p>枚举值：</p><ul><li>chat： 文本</li><li>embedding： 向量</li><li>video： 视频</li><li>rerank： 重排序</li><li>realtime： 实时语音；选择此能力时需要提供 RealtimeConfig</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Capability")]
        public string Capability{ get; set; }

        /// <summary>
        /// <p>Embedding 调度配置</p><p>传入该参数时，必须传Capability为embedding</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmbeddingConfig")]
        public EmbeddingConfig EmbeddingConfig{ get; set; }

        /// <summary>
        /// <p>Video 调度配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoConfig")]
        public VideoConfig VideoConfig{ get; set; }

        /// <summary>
        /// <p>Rerank 调度配置</p><p>传入该参数时，必须传Capability为rerank</p>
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
        /// <p>实例重定向配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedirectConfig")]
        public RedirectConfig RedirectConfig{ get; set; }

        /// <summary>
        /// <p>网络协议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Schema")]
        public string Schema{ get; set; }

        /// <summary>
        /// <p>监听端口</p><p>取值范围：[1, 65535]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public ulong? Port{ get; set; }

        /// <summary>
        /// <p>Realtime 路由配置。Capability=realtime 时需要提供，用于局部更新 realtime 能力配置。</p><p>入参限制：仅 Capability=realtime 时允许设置；不能与其他能力配置、ModelRouterName、RateLimitConfig、RouterSetting、Schema、Port、CertId、Bandwidth 或 RedirectConfig 同时修改。</p><p>未提供的子字段保留旧值；切换策略时清理旧策略参数，显式 0 生效。不接受 null。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealtimeConfig")]
        public RealtimeConfig RealtimeConfig{ get; set; }

        /// <summary>
        /// <p>QoS配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QoSConfig")]
        public QoSConfig QoSConfig{ get; set; }

        /// <summary>
        /// <p>修改推理时限（秒），取值 30～900，不传表示不修改。修改是异步任务，任务成功后才生效。</p><p>取值范围：[30, 900]</p><p>默认值：300</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InferenceTimeoutSeconds")]
        public long? InferenceTimeoutSeconds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelRouterId", this.ModelRouterId);
            this.SetParamSimple(map, prefix + "CertId", this.CertId);
            this.SetParamSimple(map, prefix + "ModelRouterName", this.ModelRouterName);
            this.SetParamObj(map, prefix + "RateLimitConfig.", this.RateLimitConfig);
            this.SetParamObj(map, prefix + "RouterSetting.", this.RouterSetting);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "Capability", this.Capability);
            this.SetParamObj(map, prefix + "EmbeddingConfig.", this.EmbeddingConfig);
            this.SetParamObj(map, prefix + "VideoConfig.", this.VideoConfig);
            this.SetParamObj(map, prefix + "RerankConfig.", this.RerankConfig);
            this.SetParamObj(map, prefix + "DecisionsConfig.", this.DecisionsConfig);
            this.SetParamObj(map, prefix + "ImageConfig.", this.ImageConfig);
            this.SetParamObj(map, prefix + "RedirectConfig.", this.RedirectConfig);
            this.SetParamSimple(map, prefix + "Schema", this.Schema);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamObj(map, prefix + "RealtimeConfig.", this.RealtimeConfig);
            this.SetParamObj(map, prefix + "QoSConfig.", this.QoSConfig);
            this.SetParamSimple(map, prefix + "InferenceTimeoutSeconds", this.InferenceTimeoutSeconds);
        }
    }
}

