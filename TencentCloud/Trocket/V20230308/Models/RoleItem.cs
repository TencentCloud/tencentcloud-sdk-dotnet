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

namespace TencentCloud.Trocket.V20230308.Models
{
    using System.Collections.Generic;

    public class RoleItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>角色名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleName")]
        public string RoleName{ get; set; }

        /// <summary>
        /// <p>是否开启消费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermRead")]
        public bool? PermRead{ get; set; }

        /// <summary>
        /// <p>是否开启生产</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermWrite")]
        public bool? PermWrite{ get; set; }

        /// <summary>
        /// <p>Access Key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKey")]
        public string AccessKey{ get; set; }

        /// <summary>
        /// <p>Secret Key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretKey")]
        public string SecretKey{ get; set; }

        /// <summary>
        /// <p>备注信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>角色的创建时间，<strong>Unix时间戳（毫秒）</strong></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public long? CreatedTime{ get; set; }

        /// <summary>
        /// <p>角色的更新时间，<strong>Unix时间戳（毫秒）</strong></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModifiedTime")]
        public long? ModifiedTime{ get; set; }

        /// <summary>
        /// <p>权限类型，默认按集群授权（Cluster：集群级别；TopicAndGroup：主题&amp;消费组级别）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermType")]
        public string PermType{ get; set; }

        /// <summary>
        /// <p>Topic和Group维度权限配置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetailedRolePerms")]
        public DetailedRolePerm[] DetailedRolePerms{ get; set; }

        /// <summary>
        /// <p>此角色对相关Topic的权限明细</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicPerm")]
        public ResourcePermVo TopicPerm{ get; set; }

        /// <summary>
        /// <p>此角色对相关ConsumeGroup的权限明细</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupPerm")]
        public ResourcePermVo GroupPerm{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RoleName", this.RoleName);
            this.SetParamSimple(map, prefix + "PermRead", this.PermRead);
            this.SetParamSimple(map, prefix + "PermWrite", this.PermWrite);
            this.SetParamSimple(map, prefix + "AccessKey", this.AccessKey);
            this.SetParamSimple(map, prefix + "SecretKey", this.SecretKey);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "ModifiedTime", this.ModifiedTime);
            this.SetParamSimple(map, prefix + "PermType", this.PermType);
            this.SetParamArrayObj(map, prefix + "DetailedRolePerms.", this.DetailedRolePerms);
            this.SetParamObj(map, prefix + "TopicPerm.", this.TopicPerm);
            this.SetParamObj(map, prefix + "GroupPerm.", this.GroupPerm);
        }
    }
}

