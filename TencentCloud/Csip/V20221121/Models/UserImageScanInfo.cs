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

    public class UserImageScanInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 账号 AppID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public long? AppID{ get; set; }

        /// <summary>
        /// 账号 UIN。账号不在集团成员中时为空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// 账号昵称。账号不在集团成员中时为空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NickName")]
        public string NickName{ get; set; }

        /// <summary>
        /// 所属订单的容器镜像扫描配额，单位：次。正式订单为购买量，试用订单为试用发放量。无配额时为 0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageScanNum")]
        public long? ImageScanNum{ get; set; }

        /// <summary>
        /// 所属订单在当前计费周期内已使用的配额，单位：次。按计费周期重置。无配额时为 0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedCount")]
        public long? UsedCount{ get; set; }

        /// <summary>
        /// 所属订单是否为试用订单
        /// 枚举值：
        /// 0：非试用（正式、隔离订单或无订单）
        /// 1：试用中
        /// 试用订单与正式订单的配额字段口径相同，前端据此区分试用中的账号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrialStatus")]
        public long? TrialStatus{ get; set; }

        /// <summary>
        /// 是否被其他账号共享容器镜像扫描配额
        /// 枚举值：
        /// 1：被共享
        /// 2：未被共享
        /// 账号已自行购买时恒为 2。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsShared")]
        public long? IsShared{ get; set; }

        /// <summary>
        /// 是否自行购买容器镜像扫描配额（包含正式、隔离、试用中的订单）
        /// 枚举值：
        /// 1：自行购买
        /// 2：未自行购买
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBuy")]
        public long? IsSelfBuy{ get; set; }

        /// <summary>
        /// 配额所属订单的账号 AppID。自行购买时为账号自身，被共享时为共享来源账号，无配额时为 0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromAppID")]
        public long? ShareFromAppID{ get; set; }

        /// <summary>
        /// ShareFromAppID 对应账号的昵称。无配额或该账号不在集团成员中时为空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromNickName")]
        public string ShareFromNickName{ get; set; }

        /// <summary>
        /// 账号在集团中的角色
        /// 枚举值：
        /// admin：管理员
        /// delegatedAdmin：委派管理员
        /// member：普通成员
        /// 账号不在集团成员中时为空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// 账号所属部门名称。未设置部门时为空字符串。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Department")]
        public string Department{ get; set; }

        /// <summary>
        /// 账号所属云类型
        /// 枚举值：
        /// 0：腾讯云
        /// 1：亚马逊云
        /// 2：微软云
        /// 3：谷歌云
        /// 4：阿里云
        /// 5：华为云
        /// 6：腾讯私有云
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudType")]
        public long? CloudType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "NickName", this.NickName);
            this.SetParamSimple(map, prefix + "ImageScanNum", this.ImageScanNum);
            this.SetParamSimple(map, prefix + "UsedCount", this.UsedCount);
            this.SetParamSimple(map, prefix + "TrialStatus", this.TrialStatus);
            this.SetParamSimple(map, prefix + "IsShared", this.IsShared);
            this.SetParamSimple(map, prefix + "IsSelfBuy", this.IsSelfBuy);
            this.SetParamSimple(map, prefix + "ShareFromAppID", this.ShareFromAppID);
            this.SetParamSimple(map, prefix + "ShareFromNickName", this.ShareFromNickName);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "Department", this.Department);
            this.SetParamSimple(map, prefix + "CloudType", this.CloudType);
        }
    }
}

