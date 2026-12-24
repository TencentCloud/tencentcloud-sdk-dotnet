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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class AutoShareOwnerAccount : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 账号 AppID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// 账号 UIN。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 账号昵称。多云账号优先返回账号自填的标识名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// 账号所属云类型
        /// 枚举值：
        /// 0：腾讯云
        /// 1：亚马逊云
        /// 2：微软云
        /// 3：谷歌云
        /// 4：阿里云
        /// 5：华为云
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }

        /// <summary>
        /// 该账号是否可管理全部集团成员。true 表示可管理全部成员；false 表示仅管理部分成员的委派管理员，不能作为订单账号保存。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManageAllMembers")]
        public bool? ManageAllMembers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
            this.SetParamSimple(map, prefix + "ManageAllMembers", this.ManageAllMembers);
        }
    }
}

