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

    public class ModifyDspmAccessRecordRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集团账号的成员id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// 来源ip
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public DspmAccessRecordId[] Id{ get; set; }

        /// <summary>
        /// 视图。ip或instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("View")]
        public string View{ get; set; }

        /// <summary>
        /// 阅读标记。 1-已阅
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Noted")]
        public long? Noted{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArrayObj(map, prefix + "Id.", this.Id);
            this.SetParamSimple(map, prefix + "View", this.View);
            this.SetParamSimple(map, prefix + "Noted", this.Noted);
        }
    }
}

