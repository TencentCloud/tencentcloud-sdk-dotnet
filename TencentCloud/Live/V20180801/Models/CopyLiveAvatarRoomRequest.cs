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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class CopyLiveAvatarRoomRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 新直播间名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 源数字人直播间 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceRoomId")]
        public string SourceRoomId{ get; set; }

        /// <summary>
        /// 是否复制话术列表。默认：true。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCopyScript")]
        public bool? IsCopyScript{ get; set; }

        /// <summary>
        /// 操作者。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public string Operator{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "SourceRoomId", this.SourceRoomId);
            this.SetParamSimple(map, prefix + "IsCopyScript", this.IsCopyScript);
            this.SetParamSimple(map, prefix + "Operator", this.Operator);
        }
    }
}

