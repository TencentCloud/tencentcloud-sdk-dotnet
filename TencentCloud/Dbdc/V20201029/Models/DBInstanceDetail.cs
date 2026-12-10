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

namespace TencentCloud.Dbdc.V20201029.Models
{
    using System.Collections.Generic;

    public class DBInstanceDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DB实例Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// DB实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// DB实例状态,-1:已隔离, 0:创建中, 1:流程中, 2:运行中, 3:未初始化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// DB实例状态描述,-1:已隔离, 0:创建中, 1:流程中, 2:运行中, 3:未初始化
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// DB实例版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbVersion")]
        public string DbVersion{ get; set; }

        /// <summary>
        /// Vip信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// Vip使用的端口号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vport")]
        public long? Vport{ get; set; }

        /// <summary>
        /// 字符串型的私有网络ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueVpcId")]
        public string UniqueVpcId{ get; set; }

        /// <summary>
        /// 字符串型的私有网络子网ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UniqueSubnetId")]
        public string UniqueSubnetId{ get; set; }

        /// <summary>
        /// 是否为分布式版本,0:否,1:是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Shard")]
        public long? Shard{ get; set; }

        /// <summary>
        /// DB实例节点数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeNum")]
        public long? NodeNum{ get; set; }

        /// <summary>
        /// CPU规格(单位:核数)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// 内存规格(单位:GB)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// 磁盘规格(单位:GB)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disk")]
        public long? Disk{ get; set; }

        /// <summary>
        /// 分布式类型的实例的分片数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardNum")]
        public long? ShardNum{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 可用区
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Db所在主机列表, 格式: m1,s1|m2,s2
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbHosts")]
        public string DbHosts{ get; set; }

        /// <summary>
        /// 主机角色, 1:主, 2:从, 3:主+从
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HostRole")]
        public long? HostRole{ get; set; }

        /// <summary>
        /// DB引擎，MySQL,Percona,MariaDB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbEngine")]
        public string DbEngine{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 可用区列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zones")]
        public string[] Zones{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamSimple(map, prefix + "DbVersion", this.DbVersion);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "Vport", this.Vport);
            this.SetParamSimple(map, prefix + "UniqueVpcId", this.UniqueVpcId);
            this.SetParamSimple(map, prefix + "UniqueSubnetId", this.UniqueSubnetId);
            this.SetParamSimple(map, prefix + "Shard", this.Shard);
            this.SetParamSimple(map, prefix + "NodeNum", this.NodeNum);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Disk", this.Disk);
            this.SetParamSimple(map, prefix + "ShardNum", this.ShardNum);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "DbHosts", this.DbHosts);
            this.SetParamSimple(map, prefix + "HostRole", this.HostRole);
            this.SetParamSimple(map, prefix + "DbEngine", this.DbEngine);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArraySimple(map, prefix + "Zones.", this.Zones);
        }
    }
}

