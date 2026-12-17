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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class UserInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用户Id，和子用户uin相同</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// <p>用户描述信息，方便区分不同用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserDescription")]
        public string UserDescription{ get; set; }

        /// <summary>
        /// <p>单独给用户绑定的权限集合</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicySet")]
        public Policy[] PolicySet{ get; set; }

        /// <summary>
        /// <p>当前用户的创建者</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Creator")]
        public string Creator{ get; set; }

        /// <summary>
        /// <p>创建时间，格式如2021-07-28 16:19:32</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>关联的工作组集合</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkGroupSet")]
        public WorkGroupMessage[] WorkGroupSet{ get; set; }

        /// <summary>
        /// <p>是否是主账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsOwner")]
        public bool? IsOwner{ get; set; }

        /// <summary>
        /// <p>用户类型。ADMIN：管理员 COMMON：普通用户。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserType")]
        public string UserType{ get; set; }

        /// <summary>
        /// <p>用户别名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserAlias")]
        public string UserAlias{ get; set; }

        /// <summary>
        /// <p>账号类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountType")]
        public string AccountType{ get; set; }

        /// <summary>
        /// <p>policy集合长度</p><p>单位：个</p><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicySetLength")]
        public ulong? PolicySetLength{ get; set; }

        /// <summary>
        /// <p>workgroup集合长度</p><p>单位：个</p><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkGroupSetLength")]
        public ulong? WorkGroupSetLength{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "UserDescription", this.UserDescription);
            this.SetParamArrayObj(map, prefix + "PolicySet.", this.PolicySet);
            this.SetParamSimple(map, prefix + "Creator", this.Creator);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArrayObj(map, prefix + "WorkGroupSet.", this.WorkGroupSet);
            this.SetParamSimple(map, prefix + "IsOwner", this.IsOwner);
            this.SetParamSimple(map, prefix + "UserType", this.UserType);
            this.SetParamSimple(map, prefix + "UserAlias", this.UserAlias);
            this.SetParamSimple(map, prefix + "AccountType", this.AccountType);
            this.SetParamSimple(map, prefix + "PolicySetLength", this.PolicySetLength);
            this.SetParamSimple(map, prefix + "WorkGroupSetLength", this.WorkGroupSetLength);
        }
    }
}

