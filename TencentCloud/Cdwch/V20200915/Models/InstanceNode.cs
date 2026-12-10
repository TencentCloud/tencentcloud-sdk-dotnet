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

namespace TencentCloud.Cdwch.V20200915.Models
{
    using System.Collections.Generic;

    public class InstanceNode : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// IP地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// 机型，如 S1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Spec")]
        public string Spec{ get; set; }

        /// <summary>
        /// cpu核数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Core")]
        public long? Core{ get; set; }

        /// <summary>
        /// 内存大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// 磁盘类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskType")]
        public string DiskType{ get; set; }

        /// <summary>
        /// 磁盘大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public long? DiskSize{ get; set; }

        /// <summary>
        /// 所属clickhouse cluster名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cluster")]
        public string Cluster{ get; set; }

        /// <summary>
        /// 节点所属的分组信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeGroups")]
        public GroupInfo[] NodeGroups{ get; set; }

        /// <summary>
        /// VPC IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rip")]
        public string Rip{ get; set; }

        /// <summary>
        /// ture的时候表示该节点上部署了chPROXY进程
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCHProxy")]
        public bool? IsCHProxy{ get; set; }

        /// <summary>
        /// 节点状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 节点uuid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UUID")]
        public string UUID{ get; set; }

        /// <summary>
        /// 区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// 去描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneDesc")]
        public string ZoneDesc{ get; set; }

        /// <summary>
        /// 真实资源id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealResourceId")]
        public string RealResourceId{ get; set; }

        /// <summary>
        /// 子网信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Spec", this.Spec);
            this.SetParamSimple(map, prefix + "Core", this.Core);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "DiskType", this.DiskType);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "Cluster", this.Cluster);
            this.SetParamArrayObj(map, prefix + "NodeGroups.", this.NodeGroups);
            this.SetParamSimple(map, prefix + "Rip", this.Rip);
            this.SetParamSimple(map, prefix + "IsCHProxy", this.IsCHProxy);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "UUID", this.UUID);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "ZoneDesc", this.ZoneDesc);
            this.SetParamSimple(map, prefix + "RealResourceId", this.RealResourceId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
        }
    }
}

