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

namespace TencentCloud.Cetcd.V20220325.Models
{
    using System.Collections.Generic;

    public class CreateEtcdInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>etcd实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>etcd所属vpc</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>etcd对外提供访问ip地址所在子网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceSubnetId")]
        public string ServiceSubnetId{ get; set; }

        /// <summary>
        /// <p>etcd部署子网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetIds")]
        public string[] SubnetIds{ get; set; }

        /// <summary>
        /// <p>etcd版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EtcdVersion")]
        public string EtcdVersion{ get; set; }

        /// <summary>
        /// <p>etcd节点个数，可选范围: 1, 3, 5</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Size")]
        public ulong? Size{ get; set; }

        /// <summary>
        /// <p>etcd集群描述信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>节点cpu</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public ulong? Cpu{ get; set; }

        /// <summary>
        /// <p>节点内存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mem")]
        public ulong? Mem{ get; set; }

        /// <summary>
        /// <p>节点存储类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>高级设置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvancedSettings")]
        public EtcdAdvancedSettings AdvancedSettings{ get; set; }

        /// <summary>
        /// <p>实例绑定安全组列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// <p>腾讯云标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>付费类型：<br>PREPAID 预付费<br>POSTPAID_BY_HOUR 后付费按小时付费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeType")]
        public string ChargeType{ get; set; }

        /// <summary>
        /// <p>预付费相关配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargePrepaid")]
        public ChargePrepaidConfig ChargePrepaid{ get; set; }

        /// <summary>
        /// <p>存储大小GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskSize")]
        public ulong? DiskSize{ get; set; }

        /// <summary>
        /// <p>删除保护，true 删除保护开启；false删除保护关闭</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletionProtection")]
        public bool? DeletionProtection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "ServiceSubnetId", this.ServiceSubnetId);
            this.SetParamArraySimple(map, prefix + "SubnetIds.", this.SubnetIds);
            this.SetParamSimple(map, prefix + "EtcdVersion", this.EtcdVersion);
            this.SetParamSimple(map, prefix + "Size", this.Size);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Mem", this.Mem);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamObj(map, prefix + "AdvancedSettings.", this.AdvancedSettings);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ChargeType", this.ChargeType);
            this.SetParamObj(map, prefix + "ChargePrepaid.", this.ChargePrepaid);
            this.SetParamSimple(map, prefix + "DiskSize", this.DiskSize);
            this.SetParamSimple(map, prefix + "DeletionProtection", this.DeletionProtection);
        }
    }
}

