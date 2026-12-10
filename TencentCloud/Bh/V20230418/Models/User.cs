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

namespace TencentCloud.Bh.V20230418.Models
{
    using System.Collections.Generic;

    public class User : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户名,1 - 128个字符 必须以英文字母开头，只能由a-zA-Z0-9以及+=,.@_-组成，支持邮箱格式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserName")]
        public string UserName{ get; set; }

        /// <summary>
        /// 用户姓名， 最大20个字符，不能包含空白字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealName")]
        public string RealName{ get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 手机号码， 大陆手机号直接填写，如果是其他国家、地区号码,按照"国家地区代码|手机号"的格式输入。如: "+852|xxxxxxxx"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string Phone{ get; set; }

        /// <summary>
        /// 电子邮件
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// 用户生效时间，如:"2021-09-22T00:00:00+00:00"
        /// 生效、失效时间不填则用户长期有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidateFrom")]
        public string ValidateFrom{ get; set; }

        /// <summary>
        /// 用户失效时间，如:"2021-09-22T00:00:00+00:00"
        /// 生效、失效时间不填则用户长期有效
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidateTo")]
        public string ValidateTo{ get; set; }

        /// <summary>
        /// 所属用户组列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupSet")]
        public Group[] GroupSet{ get; set; }

        /// <summary>
        /// 认证方式，0 - 本地，1 - LDAP，2 - OAuth
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthType")]
        public ulong? AuthType{ get; set; }

        /// <summary>
        /// 访问时间段限制， 由0、1组成的字符串，长度168(7 × 24)，代表该用户在一周中允许访问的时间段。字符串中第N个字符代表在一周中的第N个小时， 0 - 代表不允许访问，1 - 代表允许访问
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValidateTime")]
        public string ValidateTime{ get; set; }

        /// <summary>
        /// 用户所属部门（用于出参）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Department")]
        public Department Department{ get; set; }

        /// <summary>
        /// 用户所属部门（用于入参）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DepartmentId")]
        public string DepartmentId{ get; set; }

        /// <summary>
        /// 激活状态 0 - 未激活 1 - 激活
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveStatus")]
        public ulong? ActiveStatus{ get; set; }

        /// <summary>
        /// 锁定状态 0 - 未锁定 1 - 锁定
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockStatus")]
        public ulong? LockStatus{ get; set; }

        /// <summary>
        /// ukey绑定状态 0 - 未绑定 1 - 已绑定
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UKeyStatus")]
        public long? UKeyStatus{ get; set; }

        /// <summary>
        /// 状态 与Filter中一致
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 权限版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AclVersion")]
        public ulong? AclVersion{ get; set; }

        /// <summary>
        /// 用户来源，0-bh,1-ioa
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserFrom")]
        public ulong? UserFrom{ get; set; }

        /// <summary>
        /// ioa同步过来的用户相关信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IOAUserGroup")]
        public IOAUserGroup IOAUserGroup{ get; set; }

        /// <summary>
        /// cam角色用户载体
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleArn")]
        public string RoleArn{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserName", this.UserName);
            this.SetParamSimple(map, prefix + "RealName", this.RealName);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Phone", this.Phone);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "ValidateFrom", this.ValidateFrom);
            this.SetParamSimple(map, prefix + "ValidateTo", this.ValidateTo);
            this.SetParamArrayObj(map, prefix + "GroupSet.", this.GroupSet);
            this.SetParamSimple(map, prefix + "AuthType", this.AuthType);
            this.SetParamSimple(map, prefix + "ValidateTime", this.ValidateTime);
            this.SetParamObj(map, prefix + "Department.", this.Department);
            this.SetParamSimple(map, prefix + "DepartmentId", this.DepartmentId);
            this.SetParamSimple(map, prefix + "ActiveStatus", this.ActiveStatus);
            this.SetParamSimple(map, prefix + "LockStatus", this.LockStatus);
            this.SetParamSimple(map, prefix + "UKeyStatus", this.UKeyStatus);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AclVersion", this.AclVersion);
            this.SetParamSimple(map, prefix + "UserFrom", this.UserFrom);
            this.SetParamObj(map, prefix + "IOAUserGroup.", this.IOAUserGroup);
            this.SetParamSimple(map, prefix + "RoleArn", this.RoleArn);
        }
    }
}

