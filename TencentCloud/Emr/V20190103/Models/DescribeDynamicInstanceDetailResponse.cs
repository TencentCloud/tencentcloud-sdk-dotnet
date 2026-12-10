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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DescribeDynamicInstanceDetailResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>ray集群名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RayClusterName")]
        public string RayClusterName{ get; set; }

        /// <summary>
        /// <p>ray集群ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RayClusterId")]
        public long? RayClusterId{ get; set; }

        /// <summary>
        /// <p>创建类型</p><p>枚举值：</p><ul><li>1： 表单创建</li><li>2： yaml创建</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubmitType")]
        public long? SubmitType{ get; set; }

        /// <summary>
        /// <p>命名空间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>labels</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Labels")]
        public NameValue[] Labels{ get; set; }

        /// <summary>
        /// <p>Tolerations</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tolerations")]
        public Toleration[] Tolerations{ get; set; }

        /// <summary>
        /// <p>环境变量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Env")]
        public NameValue[] Env{ get; set; }

        /// <summary>
        /// <p>是否依赖 Kerberos 外部组件</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportExternalKerberosService")]
        public bool? SupportExternalKerberosService{ get; set; }

        /// <summary>
        /// <p>依赖的Kerberos集群</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KerberosCluster")]
        public string KerberosCluster{ get; set; }

        /// <summary>
        /// <p>token</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Token")]
        public string Token{ get; set; }

        /// <summary>
        /// <p>HeadGroup</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadGroupSpec")]
        public DynamicInstanceGroupSpec HeadGroupSpec{ get; set; }

        /// <summary>
        /// <p>WorkerGroup</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkerGroupSpecs")]
        public DynamicInstanceGroupSpec[] WorkerGroupSpecs{ get; set; }

        /// <summary>
        /// <p>是否开启存储配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageConfigEnabled")]
        public bool? StorageConfigEnabled{ get; set; }

        /// <summary>
        /// <p>Redis 实例信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedisInstance")]
        public RedisInstance RedisInstance{ get; set; }

        /// <summary>
        /// <p>镜像信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomImage")]
        public CustomImage CustomImage{ get; set; }

        /// <summary>
        /// <p>dashboard链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DashboardUrl")]
        public string DashboardUrl{ get; set; }

        /// <summary>
        /// <p>pod 总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPodCount")]
        public long? TotalPodCount{ get; set; }

        /// <summary>
        /// <p>是否高可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighAvailability")]
        public bool? HighAvailability{ get; set; }

        /// <summary>
        /// <p>存储信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersistentVolume")]
        public PersistentVolume PersistentVolume{ get; set; }

        /// <summary>
        /// <p>rayClusterYamlJson</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RayClusterYaml")]
        public string RayClusterYaml{ get; set; }

        /// <summary>
        /// <p>镜像信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageInfoV2")]
        public ImageInfoV2 ImageInfoV2{ get; set; }

        /// <summary>
        /// <p>是否开启日志收集</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableHistoryServer")]
        public bool? EnableHistoryServer{ get; set; }

        /// <summary>
        /// <p>tensorboard 链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TensorBoardUrl")]
        public string TensorBoardUrl{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RayClusterName", this.RayClusterName);
            this.SetParamSimple(map, prefix + "RayClusterId", this.RayClusterId);
            this.SetParamSimple(map, prefix + "SubmitType", this.SubmitType);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArrayObj(map, prefix + "Labels.", this.Labels);
            this.SetParamArrayObj(map, prefix + "Tolerations.", this.Tolerations);
            this.SetParamArrayObj(map, prefix + "Env.", this.Env);
            this.SetParamSimple(map, prefix + "SupportExternalKerberosService", this.SupportExternalKerberosService);
            this.SetParamSimple(map, prefix + "KerberosCluster", this.KerberosCluster);
            this.SetParamSimple(map, prefix + "Token", this.Token);
            this.SetParamObj(map, prefix + "HeadGroupSpec.", this.HeadGroupSpec);
            this.SetParamArrayObj(map, prefix + "WorkerGroupSpecs.", this.WorkerGroupSpecs);
            this.SetParamSimple(map, prefix + "StorageConfigEnabled", this.StorageConfigEnabled);
            this.SetParamObj(map, prefix + "RedisInstance.", this.RedisInstance);
            this.SetParamObj(map, prefix + "CustomImage.", this.CustomImage);
            this.SetParamSimple(map, prefix + "DashboardUrl", this.DashboardUrl);
            this.SetParamSimple(map, prefix + "TotalPodCount", this.TotalPodCount);
            this.SetParamSimple(map, prefix + "HighAvailability", this.HighAvailability);
            this.SetParamObj(map, prefix + "PersistentVolume.", this.PersistentVolume);
            this.SetParamSimple(map, prefix + "RayClusterYaml", this.RayClusterYaml);
            this.SetParamObj(map, prefix + "ImageInfoV2.", this.ImageInfoV2);
            this.SetParamSimple(map, prefix + "EnableHistoryServer", this.EnableHistoryServer);
            this.SetParamSimple(map, prefix + "TensorBoardUrl", this.TensorBoardUrl);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

