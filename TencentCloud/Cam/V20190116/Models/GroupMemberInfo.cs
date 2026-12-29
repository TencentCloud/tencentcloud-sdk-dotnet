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

namespace TencentCloud.Cam.V20190116.Models
{
    using System.Collections.Generic;

    public class GroupMemberInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>子用户 Uid。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uid")]
        public ulong? Uid{ get; set; }

        /// <summary>
        /// <p>子用户 Uin。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public ulong? Uin{ get; set; }

        /// <summary>
        /// <p>子用户名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>手机号。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNum")]
        public string PhoneNum{ get; set; }

        /// <summary>
        /// <p>手机区域代码。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CountryCode")]
        public string CountryCode{ get; set; }

        /// <summary>
        /// <p>是否已验证手机。0-未验证  1-验证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneFlag")]
        public ulong? PhoneFlag{ get; set; }

        /// <summary>
        /// <p>邮箱地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// <p>是否已验证邮箱。0-未验证  1-验证</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailFlag")]
        public ulong? EmailFlag{ get; set; }

        /// <summary>
        /// <p>用户类型。1-全局协作者 2-项目协作者 3-消息接收者</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserType")]
        public ulong? UserType{ get; set; }

        /// <summary>
        /// <p>创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>是否为主消息接收人。0-否 1-是</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsReceiverOwner")]
        public ulong? IsReceiverOwner{ get; set; }

        /// <summary>
        /// <p>昵称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// <p>用户组员添加时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JoinTime")]
        public string JoinTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Uid", this.Uid);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "PhoneNum", this.PhoneNum);
            this.SetParamSimple(map, prefix + "CountryCode", this.CountryCode);
            this.SetParamSimple(map, prefix + "PhoneFlag", this.PhoneFlag);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "EmailFlag", this.EmailFlag);
            this.SetParamSimple(map, prefix + "UserType", this.UserType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "IsReceiverOwner", this.IsReceiverOwner);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamSimple(map, prefix + "JoinTime", this.JoinTime);
        }
    }
}

