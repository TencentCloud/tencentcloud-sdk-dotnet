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

    public class AddDeploymentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ServiceId</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// <p>部署名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeploymentName")]
        public string DeploymentName{ get; set; }

        /// <summary>
        /// <p>推理引擎（vllm / xgboost）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Engine")]
        public string Engine{ get; set; }

        /// <summary>
        /// <p>副本数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Replicas")]
        public long? Replicas{ get; set; }

        /// <summary>
        /// <p>资源分区 ID（目标 K8s 集群分区）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourcePartitionId")]
        public string ResourcePartitionId{ get; set; }

        /// <summary>
        /// <p>模型版本（如 v1, v2），未提供时使用最新版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelVersion")]
        public string ModelVersion{ get; set; }

        /// <summary>
        /// <p>是否开启 ray head 高可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadHighAvailabilityEnabled")]
        public bool? HeadHighAvailabilityEnabled{ get; set; }

        /// <summary>
        /// <p>高级参数（JSON 字符串，可选）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedParams")]
        public string AdvancedParams{ get; set; }

        /// <summary>
        /// <p>队列名（K8s namespace）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Queue")]
        public string Queue{ get; set; }

        /// <summary>
        /// <p>是否启用弹性伸缩</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoscalingEnabled")]
        public bool? AutoscalingEnabled{ get; set; }

        /// <summary>
        /// <p>镜像名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Image")]
        public string Image{ get; set; }

        /// <summary>
        /// <p>高级参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedOptions")]
        public string AdvancedOptions{ get; set; }

        /// <summary>
        /// <p>NetworkConfig</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkConfig")]
        public string NetworkConfig{ get; set; }

        /// <summary>
        /// <p>可选：创建时一并挂载的 LoRA 模型版本（首次启动即生效）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoraBindings")]
        public LoraAdapterBinding[] LoraBindings{ get; set; }

        /// <summary>
        /// <p>用户上传代码包的原始文件名（详情页「代码引用」回显用）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodePackageOriginalName")]
        public string CodePackageOriginalName{ get; set; }

        /// <summary>
        /// <p>代码包 URI（Git URL / COS URI）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CodePackageUri")]
        public string CodePackageUri{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "DeploymentName", this.DeploymentName);
            this.SetParamSimple(map, prefix + "Engine", this.Engine);
            this.SetParamSimple(map, prefix + "Replicas", this.Replicas);
            this.SetParamSimple(map, prefix + "ResourcePartitionId", this.ResourcePartitionId);
            this.SetParamSimple(map, prefix + "ModelVersion", this.ModelVersion);
            this.SetParamSimple(map, prefix + "HeadHighAvailabilityEnabled", this.HeadHighAvailabilityEnabled);
            this.SetParamSimple(map, prefix + "AdvancedParams", this.AdvancedParams);
            this.SetParamSimple(map, prefix + "Queue", this.Queue);
            this.SetParamSimple(map, prefix + "AutoscalingEnabled", this.AutoscalingEnabled);
            this.SetParamSimple(map, prefix + "Image", this.Image);
            this.SetParamSimple(map, prefix + "AdvancedOptions", this.AdvancedOptions);
            this.SetParamSimple(map, prefix + "NetworkConfig", this.NetworkConfig);
            this.SetParamArrayObj(map, prefix + "LoraBindings.", this.LoraBindings);
            this.SetParamSimple(map, prefix + "CodePackageOriginalName", this.CodePackageOriginalName);
            this.SetParamSimple(map, prefix + "CodePackageUri", this.CodePackageUri);
        }
    }
}

