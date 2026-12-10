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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class CreateVulScanTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>本地镜像扫描范围类型</p><p>枚举值：</p><ul><li>ALL： 全部本地镜像</li><li>NOT_SCAN： 全部已授权未扫描本地镜像</li><li>IMAGEIDS： 自选本地镜像ID</li><li>CLUSTER： 集群筛选</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalImageScanType")]
        public string LocalImageScanType{ get; set; }

        /// <summary>
        /// <p>根据已授权的本地镜像IDs扫描，优先权高于根据满足条件的已授权的本地镜像。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalImageIDs")]
        public string[] LocalImageIDs{ get; set; }

        /// <summary>
        /// <p>仓库镜像扫描范围类型。ALL:全部仓库镜像，NOT_SCAN：全部已授权未扫描仓库镜像，IMAGEIDS:自选仓库镜像ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryImageScanType")]
        public string RegistryImageScanType{ get; set; }

        /// <summary>
        /// <p>根据已授权的仓库镜像IDs扫描，优先权高于根据满足条件的已授权的仓库镜像。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryImageIDs")]
        public ulong?[] RegistryImageIDs{ get; set; }

        /// <summary>
        /// <p>本地镜像重新漏洞扫描时的任务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalTaskID")]
        public long? LocalTaskID{ get; set; }

        /// <summary>
        /// <p>仓库镜像重新漏洞扫描时的任务ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryTaskID")]
        public long? RegistryTaskID{ get; set; }

        /// <summary>
        /// <p>本地镜像容器运行中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalImageContainerRunning")]
        public bool? LocalImageContainerRunning{ get; set; }

        /// <summary>
        /// <p>仓库镜像容器运行中</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryImageContainerRunning")]
        public bool? RegistryImageContainerRunning{ get; set; }

        /// <summary>
        /// <p>仓库镜像是否是最新</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLatest")]
        public bool? IsLatest{ get; set; }

        /// <summary>
        /// <p>要剔除的本地镜像id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeLocalImageIDs")]
        public string[] ExcludeLocalImageIDs{ get; set; }

        /// <summary>
        /// <p>要剔除的仓库镜像id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeRegistryImageIDs")]
        public ulong?[] ExcludeRegistryImageIDs{ get; set; }

        /// <summary>
        /// <p>集群id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalClusterIDs")]
        public string[] LocalClusterIDs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LocalImageScanType", this.LocalImageScanType);
            this.SetParamArraySimple(map, prefix + "LocalImageIDs.", this.LocalImageIDs);
            this.SetParamSimple(map, prefix + "RegistryImageScanType", this.RegistryImageScanType);
            this.SetParamArraySimple(map, prefix + "RegistryImageIDs.", this.RegistryImageIDs);
            this.SetParamSimple(map, prefix + "LocalTaskID", this.LocalTaskID);
            this.SetParamSimple(map, prefix + "RegistryTaskID", this.RegistryTaskID);
            this.SetParamSimple(map, prefix + "LocalImageContainerRunning", this.LocalImageContainerRunning);
            this.SetParamSimple(map, prefix + "RegistryImageContainerRunning", this.RegistryImageContainerRunning);
            this.SetParamSimple(map, prefix + "IsLatest", this.IsLatest);
            this.SetParamArraySimple(map, prefix + "ExcludeLocalImageIDs.", this.ExcludeLocalImageIDs);
            this.SetParamArraySimple(map, prefix + "ExcludeRegistryImageIDs.", this.ExcludeRegistryImageIDs);
            this.SetParamArraySimple(map, prefix + "LocalClusterIDs.", this.LocalClusterIDs);
        }
    }
}

