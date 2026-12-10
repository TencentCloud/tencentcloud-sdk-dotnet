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

namespace TencentCloud.Ame.V20190916.Models
{
    using System.Collections.Generic;

    public class TRTCJoinRoomInput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 签名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sign")]
        public string Sign{ get; set; }

        /// <summary>
        /// 房间号。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public string RoomId{ get; set; }

        /// <summary>
        /// 推流应用ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public string SdkAppId{ get; set; }

        /// <summary>
        /// 用户唯一标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserId")]
        public string UserId{ get; set; }

        /// <summary>
        /// 进房钥匙，若需要权限控制请携带该参数。
        ///  [privateMapKey 权限设置](/document/product/647/32240) 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateMapKey")]
        public string PrivateMapKey{ get; set; }

        /// <summary>
        /// 用户角色，目前支持两种角色：
        /// <li>anchor：主播</li>
        /// <li>audience：观众</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// TRTC房间号的类型：
        /// <li>Integer：数字类型</li>
        /// <li> String：字符串类型</li>
        /// 默认为：Integer 。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomIdType")]
        public string RoomIdType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Sign", this.Sign);
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "UserId", this.UserId);
            this.SetParamSimple(map, prefix + "PrivateMapKey", this.PrivateMapKey);
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "RoomIdType", this.RoomIdType);
        }
    }
}

