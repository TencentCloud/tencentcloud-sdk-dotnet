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

    public class CreateInstanceNewRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// <p>是否高可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HaFlag")]
        public bool? HaFlag{ get; set; }

        /// <summary>
        /// <p>私有网络</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserVPCId")]
        public string UserVPCId{ get; set; }

        /// <summary>
        /// <p>子网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserSubnetId")]
        public string UserSubnetId{ get; set; }

        /// <summary>
        /// <p>系统版本</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductVersion")]
        public string ProductVersion{ get; set; }

        /// <summary>
        /// <p>计费方式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChargeProperties")]
        public Charge ChargeProperties{ get; set; }

        /// <summary>
        /// <p>实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>数据节点<br>SpecName从DescribeSpec接口中返回的DataSpec.Name获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSpec")]
        public NodeSpec DataSpec{ get; set; }

        /// <summary>
        /// <p>标签列表（废弃）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        [System.Obsolete]
        public Tag Tags{ get; set; }

        /// <summary>
        /// <p>日志主题ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClsLogSetId")]
        public string ClsLogSetId{ get; set; }

        /// <summary>
        /// <p>COS桶名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosBucketName")]
        public string CosBucketName{ get; set; }

        /// <summary>
        /// <p>是否是裸盘挂载，默认值 0 为 未挂载，1 为挂载。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountDiskType")]
        public long? MountDiskType{ get; set; }

        /// <summary>
        /// <p>是否是ZK高可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HAZk")]
        public bool? HAZk{ get; set; }

        /// <summary>
        /// <p>ZK节点SpecName从DescribeSpec接口中返回的CommonSpec结构体的Name（ZK节点）获取</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CommonSpec")]
        public NodeSpec CommonSpec{ get; set; }

        /// <summary>
        /// <p>标签列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagItems")]
        public Tag[] TagItems{ get; set; }

        /// <summary>
        /// <p>副可用区信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecondaryZoneInfo")]
        public SecondaryZoneInfo[] SecondaryZoneInfo{ get; set; }

        /// <summary>
        /// <p>default账号登录实例的密码。8-16个字符，至少包含大写字母、小写字母、数字和特殊字符!@#%^*中的三种，第一个字符不能为特殊字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CkDefaultUserPwd")]
        public string CkDefaultUserPwd{ get; set; }

        /// <summary>
        /// <p>集群类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "HaFlag", this.HaFlag);
            this.SetParamSimple(map, prefix + "UserVPCId", this.UserVPCId);
            this.SetParamSimple(map, prefix + "UserSubnetId", this.UserSubnetId);
            this.SetParamSimple(map, prefix + "ProductVersion", this.ProductVersion);
            this.SetParamObj(map, prefix + "ChargeProperties.", this.ChargeProperties);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamObj(map, prefix + "DataSpec.", this.DataSpec);
            this.SetParamObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "ClsLogSetId", this.ClsLogSetId);
            this.SetParamSimple(map, prefix + "CosBucketName", this.CosBucketName);
            this.SetParamSimple(map, prefix + "MountDiskType", this.MountDiskType);
            this.SetParamSimple(map, prefix + "HAZk", this.HAZk);
            this.SetParamObj(map, prefix + "CommonSpec.", this.CommonSpec);
            this.SetParamArrayObj(map, prefix + "TagItems.", this.TagItems);
            this.SetParamArrayObj(map, prefix + "SecondaryZoneInfo.", this.SecondaryZoneInfo);
            this.SetParamSimple(map, prefix + "CkDefaultUserPwd", this.CkDefaultUserPwd);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
        }
    }
}

