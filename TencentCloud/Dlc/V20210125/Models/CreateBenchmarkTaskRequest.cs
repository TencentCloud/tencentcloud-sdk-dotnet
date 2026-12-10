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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class CreateBenchmarkTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>推理服务Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>任务名称（可选，不填则自动生成）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>每个 Prompt 的平均输入 Token 数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputTokens")]
        public ulong? InputTokens{ get; set; }

        /// <summary>
        /// <p>模型输出的最大 Token 数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputTokens")]
        public ulong? OutputTokens{ get; set; }

        /// <summary>
        /// <p>每秒发送的请求数 (QPS)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestsPerSecond")]
        public float? RequestsPerSecond{ get; set; }

        /// <summary>
        /// <p>最大同时并发请求数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public ulong? MaxConcurrency{ get; set; }

        /// <summary>
        /// <p>评测使用的 Prompt 总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPrompts")]
        public ulong? TotalPrompts{ get; set; }

        /// <summary>
        /// <p>是否经 Ingress 网关访问推理服务（默认 true；false 则集群内直连 SVC）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseGateway")]
        public bool? UseGateway{ get; set; }

        /// <summary>
        /// <p>ray部署集群Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeploymentId")]
        public string DeploymentId{ get; set; }

        /// <summary>
        /// <p>apiKey的Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyId")]
        public string ApiKeyId{ get; set; }

        /// <summary>
        /// <p>评测容器所在资源包 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourcePartitionId")]
        public string ResourcePartitionId{ get; set; }

        /// <summary>
        /// <p>评测容器所在资源包下的资源组名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Queue")]
        public string Queue{ get; set; }

        /// <summary>
        /// <p>评测容器计费项（规格）。仅允许 CPU 计费项。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingItem")]
        public string BillingItem{ get; set; }

        /// <summary>
        /// <p>评测容器计费项规格倍数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Spec")]
        public long? Spec{ get; set; }

        /// <summary>
        /// <p>评测路由模型（可选）：基座或 &quot;&lt;基座&gt;:&lt;LoRA Adapter 别名&gt;&quot;，不传默认压测基座</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelIdentifier")]
        public string ModelIdentifier{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "InputTokens", this.InputTokens);
            this.SetParamSimple(map, prefix + "OutputTokens", this.OutputTokens);
            this.SetParamSimple(map, prefix + "RequestsPerSecond", this.RequestsPerSecond);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
            this.SetParamSimple(map, prefix + "TotalPrompts", this.TotalPrompts);
            this.SetParamSimple(map, prefix + "UseGateway", this.UseGateway);
            this.SetParamSimple(map, prefix + "DeploymentId", this.DeploymentId);
            this.SetParamSimple(map, prefix + "ApiKeyId", this.ApiKeyId);
            this.SetParamSimple(map, prefix + "ResourcePartitionId", this.ResourcePartitionId);
            this.SetParamSimple(map, prefix + "Queue", this.Queue);
            this.SetParamSimple(map, prefix + "BillingItem", this.BillingItem);
            this.SetParamSimple(map, prefix + "Spec", this.Spec);
            this.SetParamSimple(map, prefix + "ModelIdentifier", this.ModelIdentifier);
        }
    }
}

