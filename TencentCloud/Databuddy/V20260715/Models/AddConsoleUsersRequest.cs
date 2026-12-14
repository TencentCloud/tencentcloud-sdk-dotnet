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

    public class AddConsoleUsersRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>角色 ID 列表，可通过 ListConsoleRoles 接口获取</p><p>枚举值：</p><ul><li>2001： 控制台管理员</li><li>2002： 控制台成员</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleIds")]
        public string[] RoleIds{ get; set; }

        /// <summary>
        /// <p>用户 UIN 列表，单次最多100个，与 UserNames 二选一必传，同时传入或均不传入将返回错误。仅支持添加 CAM 中已存在的账号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserUins")]
        public string[] UserUins{ get; set; }

        /// <summary>
        /// <p>要创建的角色SSO账号名列表，与 UserUins 二选一必传，同时传入或均不传入将返回错误</p><p>入参限制：字母、数字以及 +=,.@-_ 字符，最长 64 个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserNames")]
        public string[] UserNames{ get; set; }

        /// <summary>
        /// <p>Cam角色ID</p><p>身份提供商类型为SAML，且支持控制台登录的角色ID，您可以调用GetRole接口获取Role id：https://cloud.tencent.com/document/product/598/36221</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CamRoleId")]
        public string CamRoleId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "RoleIds.", this.RoleIds);
            this.SetParamArraySimple(map, prefix + "UserUins.", this.UserUins);
            this.SetParamArraySimple(map, prefix + "UserNames.", this.UserNames);
            this.SetParamSimple(map, prefix + "CamRoleId", this.CamRoleId);
        }
    }
}

