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

namespace TencentCloud.Ioa.V20220601.Models
{
    using System.Collections.Generic;

    public class NetDeviceDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>设备ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// <p>设备名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>IP地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }

        /// <summary>
        /// <p>MAC地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mac")]
        public string Mac{ get; set; }

        /// <summary>
        /// <p>CoA端口</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoAPort")]
        public long? CoAPort{ get; set; }

        /// <summary>
        /// <p>开启能力类型（1:访客wifi, 2:员工wifi, 3:有线）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UseType")]
        public long?[] UseType{ get; set; }

        /// <summary>
        /// <p>共享密钥</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Secret")]
        public string Secret{ get; set; }

        /// <summary>
        /// <p>认证地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthAddress")]
        public string AuthAddress{ get; set; }

        /// <summary>
        /// <p>用户名字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsernameField")]
        public string UsernameField{ get; set; }

        /// <summary>
        /// <p>密码字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PasswordField")]
        public string PasswordField{ get; set; }

        /// <summary>
        /// <p>品牌</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Brand")]
        public string Brand{ get; set; }

        /// <summary>
        /// <p>自定义字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomField")]
        public string CustomField{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
            this.SetParamSimple(map, prefix + "Mac", this.Mac);
            this.SetParamSimple(map, prefix + "CoAPort", this.CoAPort);
            this.SetParamArraySimple(map, prefix + "UseType.", this.UseType);
            this.SetParamSimple(map, prefix + "Secret", this.Secret);
            this.SetParamSimple(map, prefix + "AuthAddress", this.AuthAddress);
            this.SetParamSimple(map, prefix + "UsernameField", this.UsernameField);
            this.SetParamSimple(map, prefix + "PasswordField", this.PasswordField);
            this.SetParamSimple(map, prefix + "Brand", this.Brand);
            this.SetParamSimple(map, prefix + "CustomField", this.CustomField);
        }
    }
}

