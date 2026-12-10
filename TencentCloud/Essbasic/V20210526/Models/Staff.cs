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

namespace TencentCloud.Essbasic.V20210526.Models
{
    using System.Collections.Generic;

    public class Staff : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 员工在电子签平台的用户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 显示的员工名
        /// 注意：该字段返回的是打码信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// 员工手机号
        /// 注意：该字段返回的是打码信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mobile")]
        public string Mobile{ get; set; }

        /// <summary>
        /// 员工邮箱
        /// 注意：该字段返回的是打码信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// 员工在第三方应用平台的用户ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenId")]
        public string OpenId{ get; set; }

        /// <summary>
        /// 员工角色
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Roles")]
        public StaffRole[] Roles{ get; set; }

        /// <summary>
        /// 员工部门
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Department")]
        public Department Department{ get; set; }

        /// <summary>
        /// 员工是否实名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Verified")]
        public bool? Verified{ get; set; }

        /// <summary>
        /// 员工创建时间戳，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedOn")]
        public long? CreatedOn{ get; set; }

        /// <summary>
        /// 员工实名时间戳，单位秒
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VerifiedOn")]
        public long? VerifiedOn{ get; set; }

        /// <summary>
        /// 员工是否离职：0-未离职，1-离职
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuiteJob")]
        public long? QuiteJob{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "Mobile", this.Mobile);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "OpenId", this.OpenId);
            this.SetParamArrayObj(map, prefix + "Roles.", this.Roles);
            this.SetParamObj(map, prefix + "Department.", this.Department);
            this.SetParamSimple(map, prefix + "Verified", this.Verified);
            this.SetParamSimple(map, prefix + "CreatedOn", this.CreatedOn);
            this.SetParamSimple(map, prefix + "VerifiedOn", this.VerifiedOn);
            this.SetParamSimple(map, prefix + "QuiteJob", this.QuiteJob);
        }
    }
}

