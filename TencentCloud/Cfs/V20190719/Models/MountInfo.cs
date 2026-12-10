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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class MountInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>文件系统 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemId")]
        public string FileSystemId{ get; set; }

        /// <summary>
        /// <p>挂载点 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MountTargetId")]
        public string MountTargetId{ get; set; }

        /// <summary>
        /// <p>挂载点 IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpAddress")]
        public string IpAddress{ get; set; }

        /// <summary>
        /// <p>挂载根目录</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FSID")]
        public string FSID{ get; set; }

        /// <summary>
        /// <p>挂载点状态，包括creating：创建中；available：运行中；<br>deleting：删除中；<br>create_failed： 创建失败</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LifeCycleState")]
        public string LifeCycleState{ get; set; }

        /// <summary>
        /// <p>网络类型，包括VPC,CCN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInterface")]
        public string NetworkInterface{ get; set; }

        /// <summary>
        /// <p>私有网络 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>私有网络名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// <p>子网 Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>子网名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetName")]
        public string SubnetName{ get; set; }

        /// <summary>
        /// <p>CFS Turbo使用的云联网ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnID")]
        public string CcnID{ get; set; }

        /// <summary>
        /// <p>云联网中CFS Turbo使用的网段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrBlock")]
        public string CidrBlock{ get; set; }

        /// <summary>
        /// <p>占用用户ip列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerList")]
        public string[] ServerList{ get; set; }

        /// <summary>
        /// <p>是否占用超过200个ip</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerListTruncated")]
        public bool? ServerListTruncated{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FileSystemId", this.FileSystemId);
            this.SetParamSimple(map, prefix + "MountTargetId", this.MountTargetId);
            this.SetParamSimple(map, prefix + "IpAddress", this.IpAddress);
            this.SetParamSimple(map, prefix + "FSID", this.FSID);
            this.SetParamSimple(map, prefix + "LifeCycleState", this.LifeCycleState);
            this.SetParamSimple(map, prefix + "NetworkInterface", this.NetworkInterface);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "SubnetName", this.SubnetName);
            this.SetParamSimple(map, prefix + "CcnID", this.CcnID);
            this.SetParamSimple(map, prefix + "CidrBlock", this.CidrBlock);
            this.SetParamArraySimple(map, prefix + "ServerList.", this.ServerList);
            this.SetParamSimple(map, prefix + "ServerListTruncated", this.ServerListTruncated);
        }
    }
}

