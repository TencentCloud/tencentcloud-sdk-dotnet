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

namespace TencentCloud.Tem.V20210701.Models
{
    using System.Collections.Generic;

    public class CreateEnvironmentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 环境名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvironmentName")]
        public string EnvironmentName{ get; set; }

        /// <summary>
        /// 环境描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 私有网络名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vpc")]
        public string Vpc{ get; set; }

        /// <summary>
        /// 子网列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetIds")]
        public string[] SubnetIds{ get; set; }

        /// <summary>
        /// Kubernetes 版本号，如 1.16.9
        /// </summary>
        [Newtonsoft.Json.JsonProperty("K8sVersion")]
        public string K8sVersion{ get; set; }

        /// <summary>
        /// 来源渠道
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceChannel")]
        public long? SourceChannel{ get; set; }

        /// <summary>
        /// 是否开启tsw服务。默认值：false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableTswTraceService")]
        public bool? EnableTswTraceService{ get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// 环境类型：test、pre、prod。默认值：prod
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvType")]
        public string EnvType{ get; set; }

        /// <summary>
        /// 创建环境的region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateRegion")]
        public string CreateRegion{ get; set; }

        /// <summary>
        /// 是否创建私有网络.默认值:true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetupVpc")]
        public bool? SetupVpc{ get; set; }

        /// <summary>
        /// 是否创建 Prometheus 实例。默认值：false
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SetupPrometheus")]
        public bool? SetupPrometheus{ get; set; }

        /// <summary>
        /// Prometheus 实例 ID，可在 Prometheus 控制台实例列表中查看，或通过 Prometheus 实例列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrometheusId")]
        public string PrometheusId{ get; set; }

        /// <summary>
        /// APM 实例 ID，可在 APM 控制台实例列表中查看，或通过 APM 实例列表接口获取
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApmId")]
        public string ApmId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvironmentName", this.EnvironmentName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Vpc", this.Vpc);
            this.SetParamArraySimple(map, prefix + "SubnetIds.", this.SubnetIds);
            this.SetParamSimple(map, prefix + "K8sVersion", this.K8sVersion);
            this.SetParamSimple(map, prefix + "SourceChannel", this.SourceChannel);
            this.SetParamSimple(map, prefix + "EnableTswTraceService", this.EnableTswTraceService);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "EnvType", this.EnvType);
            this.SetParamSimple(map, prefix + "CreateRegion", this.CreateRegion);
            this.SetParamSimple(map, prefix + "SetupVpc", this.SetupVpc);
            this.SetParamSimple(map, prefix + "SetupPrometheus", this.SetupPrometheus);
            this.SetParamSimple(map, prefix + "PrometheusId", this.PrometheusId);
            this.SetParamSimple(map, prefix + "ApmId", this.ApmId);
        }
    }
}

