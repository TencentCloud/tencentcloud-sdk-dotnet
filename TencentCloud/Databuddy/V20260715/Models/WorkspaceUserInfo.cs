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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class WorkspaceUserInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>用户UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserUin")]
        public string UserUin{ get; set; }

        /// <summary>
        /// <p>用户名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// <p>昵称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nickname")]
        public string Nickname{ get; set; }

        /// <summary>
        /// <p>角色列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Roles")]
        public RoleBasicInfo[] Roles{ get; set; }

        /// <summary>
        /// <p>用户来源，group：用户组、user：用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserSource")]
        public string UserSource{ get; set; }

        /// <summary>
        /// <p>创建时间，毫秒时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间，毫秒时间戳</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>是否主账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsOwner")]
        public bool? IsOwner{ get; set; }

        /// <summary>
        /// <p>0: 普通用户 1: entraId用户</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserTag")]
        public long? UserTag{ get; set; }

        /// <summary>
        /// <p>是否具有 admin 权限的子账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAdmin")]
        public bool? IsAdmin{ get; set; }

        /// <summary>
        /// <p>合并后标签（用户直绑 + 用户组继承）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public UserTagInfo[] Tags{ get; set; }

        /// <summary>
        /// <p>CAM用户绑定的手机号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNum")]
        public string PhoneNum{ get; set; }

        /// <summary>
        /// <p>CAM用户绑定的邮箱地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserUin", this.UserUin);
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "Nickname", this.Nickname);
            this.SetParamArrayObj(map, prefix + "Roles.", this.Roles);
            this.SetParamSimple(map, prefix + "UserSource", this.UserSource);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "IsOwner", this.IsOwner);
            this.SetParamSimple(map, prefix + "UserTag", this.UserTag);
            this.SetParamSimple(map, prefix + "IsAdmin", this.IsAdmin);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "PhoneNum", this.PhoneNum);
            this.SetParamSimple(map, prefix + "Email", this.Email);
        }
    }
}

