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

namespace TencentCloud.Essbasic.V20201222.Models
{
    using System.Collections.Generic;

    public class CreateUserAndSealRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 调用方信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Caller")]
        public Caller Caller{ get; set; }

        /// <summary>
        /// 第三方平台唯一标识，要求应用内OpenId唯一
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenId")]
        public string OpenId{ get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 用户证件类型：
        /// 1. ID_CARD - 居民身份证
        /// 5. HOUSEHOLD_REGISTER - 户口本
        /// 6. TEMP_ID_CARD - 临时居民身份证
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardType")]
        public string IdCardType{ get; set; }

        /// <summary>
        /// 用户证件号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCardNumber")]
        public string IdCardNumber{ get; set; }

        /// <summary>
        /// 请求生成个人印章的客户端IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceIp")]
        public string SourceIp{ get; set; }

        /// <summary>
        /// 用户手机号码，不要求唯一
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mobile")]
        public string Mobile{ get; set; }

        /// <summary>
        /// 用户邮箱，不要求唯一
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Email")]
        public string Email{ get; set; }

        /// <summary>
        /// 默认印章名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SealName")]
        public string SealName{ get; set; }

        /// <summary>
        /// 是否以OpenId作为UserId (为true时将直接以OpenId生成腾讯电子签平台的UserId)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseOpenId")]
        public bool? UseOpenId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Caller.", this.Caller);
            this.SetParamSimple(map, prefix + "OpenId", this.OpenId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "IdCardType", this.IdCardType);
            this.SetParamSimple(map, prefix + "IdCardNumber", this.IdCardNumber);
            this.SetParamSimple(map, prefix + "SourceIp", this.SourceIp);
            this.SetParamSimple(map, prefix + "Mobile", this.Mobile);
            this.SetParamSimple(map, prefix + "Email", this.Email);
            this.SetParamSimple(map, prefix + "SealName", this.SealName);
            this.SetParamSimple(map, prefix + "UseOpenId", this.UseOpenId);
        }
    }
}

