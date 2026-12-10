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

namespace TencentCloud.Bizlive.V20190313.Models
{
    using System.Collections.Generic;

    public class RegisterIMRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 用户昵称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nickname")]
        public string Nickname{ get; set; }

        /// <summary>
        /// 用户唯一ID，建议采用用户小程序OpenID加盐形式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 用户头像URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeadImgUrl")]
        public string HeadImgUrl{ get; set; }

        /// <summary>
        /// 用户身份，默认值：0，表示无特殊身份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public long? Level{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Nickname", this.Nickname);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "HeadImgUrl", this.HeadImgUrl);
            this.SetParamSimple(map, prefix + "Level", this.Level);
        }
    }
}

