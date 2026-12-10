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

namespace TencentCloud.Mna.V20210119.Models
{
    using System.Collections.Generic;

    public class GroupInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>分组ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>分组名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupName")]
        public string GroupName{ get; set; }

        /// <summary>
        /// <p>分组创建的时间，单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>分组更新的时间，单位：ms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>分组描述</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>分组中的设备数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceNum")]
        public long? DeviceNum{ get; set; }

        /// <summary>
        /// <p>分组是否已配置可接入集群。</p><p>枚举值：</p><ul><li>0： 未配置</li><li>1： 已配置</li></ul><p>「未配置」与「已配置为空」两种状态下 AllowedClusterIds 均为空列表，需以本字段区分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessClustersConfigured")]
        public ulong? AccessClustersConfigured{ get; set; }

        /// <summary>
        /// <p>分组配置的可接入自有网关集群 ID 列表；未配置或已配置为空均返回空列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowedClusterIds")]
        public string[] AllowedClusterIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "GroupName", this.GroupName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "DeviceNum", this.DeviceNum);
            this.SetParamSimple(map, prefix + "AccessClustersConfigured", this.AccessClustersConfigured);
            this.SetParamArraySimple(map, prefix + "AllowedClusterIds.", this.AllowedClusterIds);
        }
    }
}

