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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class CreateInstanceNewRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>FE规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FeSpec")]
        public CreateInstanceSpec FeSpec{ get; set; }

        /// <summary>
        /// <p>BE规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BeSpec")]
        public CreateInstanceSpec BeSpec{ get; set; }

        /// <summary>
        /// <p>是否高可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HaFlag")]
        public bool? HaFlag{ get; set; }

        /// <summary>
        /// <p>用户VPCID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserVPCId")]
        public string UserVPCId{ get; set; }

        /// <summary>
        /// <p>用户子网ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserSubnetId")]
        public string UserSubnetId{ get; set; }

        /// <summary>
        /// <p>产品版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductVersion")]
        public string ProductVersion{ get; set; }

        /// <summary>
        /// <p>付费类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeProperties")]
        public ChargeProperties ChargeProperties{ get; set; }

        /// <summary>
        /// <p>实例名字</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>数据库密码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DorisUserPwd")]
        public string DorisUserPwd{ get; set; }

        /// <summary>
        /// <p>标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>高可用类型：<br>0：非高可用（只有1个FE，FeSpec.CreateInstanceSpec.Count=1），<br>1：读高可用（至少需部署3个FE，FeSpec.CreateInstanceSpec.Count&gt;=3，且为奇数），<br>2：读写高可用（至少需部署5个FE，FeSpec.CreateInstanceSpec.Count&gt;=5，且为奇数）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HaType")]
        public long? HaType{ get; set; }

        /// <summary>
        /// <p>表名大小写是否敏感，0：敏感；1：不敏感，以小写进行比较；2：不敏感，表名改为以小写存储</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CaseSensitive")]
        public long? CaseSensitive{ get; set; }

        /// <summary>
        /// <p>是否开启多可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableMultiZones")]
        public bool? EnableMultiZones{ get; set; }

        /// <summary>
        /// <p>开启多可用区后，用户的所有可用区和子网信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserMultiZoneInfos")]
        [System.Obsolete]
        public NetworkInfo UserMultiZoneInfos{ get; set; }

        /// <summary>
        /// <p>开启多可用区后，用户的所有可用区和子网信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserMultiZoneInfoArr")]
        public NetworkInfo[] UserMultiZoneInfoArr{ get; set; }

        /// <summary>
        /// <p>是否存算分离</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSSC")]
        public bool? IsSSC{ get; set; }

        /// <summary>
        /// <p>CU数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSCCU")]
        public long? SSCCU{ get; set; }

        /// <summary>
        /// <p>缓存盘大小</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheDiskSize")]
        [System.Obsolete]
        public string CacheDiskSize{ get; set; }

        /// <summary>
        /// <p>缓存盘大小</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheDataDiskSize")]
        public long? CacheDataDiskSize{ get; set; }

        /// <summary>
        /// <p>缓存盘介质，仅存算分离（IsSSC=true）时有效：CLOUD_HSSD=增强型SSD，ELASTIC_REMOTE_SSD=单副本SSD</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheDiskType")]
        public string CacheDiskType{ get; set; }

        /// <summary>
        /// <p>磁盘加密</p><p>默认为0不加密，1表示加密</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DiskEncrypt")]
        public long? DiskEncrypt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamObj(map, prefix + "FeSpec.", this.FeSpec);
            this.SetParamObj(map, prefix + "BeSpec.", this.BeSpec);
            this.SetParamSimple(map, prefix + "HaFlag", this.HaFlag);
            this.SetParamSimple(map, prefix + "UserVPCId", this.UserVPCId);
            this.SetParamSimple(map, prefix + "UserSubnetId", this.UserSubnetId);
            this.SetParamSimple(map, prefix + "ProductVersion", this.ProductVersion);
            this.SetParamObj(map, prefix + "ChargeProperties.", this.ChargeProperties);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "DorisUserPwd", this.DorisUserPwd);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "HaType", this.HaType);
            this.SetParamSimple(map, prefix + "CaseSensitive", this.CaseSensitive);
            this.SetParamSimple(map, prefix + "EnableMultiZones", this.EnableMultiZones);
            this.SetParamObj(map, prefix + "UserMultiZoneInfos.", this.UserMultiZoneInfos);
            this.SetParamArrayObj(map, prefix + "UserMultiZoneInfoArr.", this.UserMultiZoneInfoArr);
            this.SetParamSimple(map, prefix + "IsSSC", this.IsSSC);
            this.SetParamSimple(map, prefix + "SSCCU", this.SSCCU);
            this.SetParamSimple(map, prefix + "CacheDiskSize", this.CacheDiskSize);
            this.SetParamSimple(map, prefix + "CacheDataDiskSize", this.CacheDataDiskSize);
            this.SetParamSimple(map, prefix + "CacheDiskType", this.CacheDiskType);
            this.SetParamSimple(map, prefix + "DiskEncrypt", this.DiskEncrypt);
        }
    }
}

