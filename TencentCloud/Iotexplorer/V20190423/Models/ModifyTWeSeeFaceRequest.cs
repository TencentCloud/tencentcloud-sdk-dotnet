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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class ModifyTWeSeeFaceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 产品 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 人员 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonId")]
        public string PersonId{ get; set; }

        /// <summary>
        /// 人脸 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceId")]
        public string FaceId{ get; set; }

        /// <summary>
        /// 通道 ID，默认值为 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public ulong? ChannelId{ get; set; }

        /// <summary>
        /// 是否设为代表人脸。关联未归属的人脸时，默认值为 true
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPrototype")]
        public bool? IsPrototype{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "PersonId", this.PersonId);
            this.SetParamSimple(map, prefix + "FaceId", this.FaceId);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "IsPrototype", this.IsPrototype);
        }
    }
}

