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

namespace TencentCloud.Goosefs.V20220519.Models
{
    using System.Collections.Generic;

    public class ClusterInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>集群名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>子网所在的可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>集群类型, 可填goosefs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>集群状态 ACTIVE(运行中), CREATING(创建中), DESTROYING(销毁中), FAIL(创建失败),Expanding(扩容中)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>vpc ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>子网ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新属性时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifyTime")]
        public string ModifyTime{ get; set; }

        /// <summary>
        /// <p>Tag数组</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tag")]
        public Tag[] Tag{ get; set; }

        /// <summary>
        /// <p>集群版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoftVersion")]
        public string SoftVersion{ get; set; }

        /// <summary>
        /// <p>集群部署模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterDeployType")]
        public string ClusterDeployType{ get; set; }

        /// <summary>
        /// <p>集群容量，master 托管模式时=纳管 worker 容量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataCapacity")]
        public long? DataCapacity{ get; set; }

        /// <summary>
        /// <p>master 节点数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MasterNodeCount")]
        public long? MasterNodeCount{ get; set; }

        /// <summary>
        /// <p>worker 节点数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkerNodeCount")]
        public long? WorkerNodeCount{ get; set; }

        /// <summary>
        /// <p>client 节点数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientNodeCount")]
        public long? ClientNodeCount{ get; set; }

        /// <summary>
        /// <p>拥有者Uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public ulong? OwnerUin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "ModifyTime", this.ModifyTime);
            this.SetParamArrayObj(map, prefix + "Tag.", this.Tag);
            this.SetParamSimple(map, prefix + "SoftVersion", this.SoftVersion);
            this.SetParamSimple(map, prefix + "ClusterDeployType", this.ClusterDeployType);
            this.SetParamSimple(map, prefix + "DataCapacity", this.DataCapacity);
            this.SetParamSimple(map, prefix + "MasterNodeCount", this.MasterNodeCount);
            this.SetParamSimple(map, prefix + "WorkerNodeCount", this.WorkerNodeCount);
            this.SetParamSimple(map, prefix + "ClientNodeCount", this.ClientNodeCount);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
        }
    }
}

