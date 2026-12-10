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

namespace TencentCloud.Iai.V20200303.Models
{
    using System.Collections.Generic;

    public class ModifyPersonBaseInfoRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 人员ID，取值为创建人员接口中的PersonId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonId")]
        public string PersonId{ get; set; }

        /// <summary>
        /// 需要修改的人员名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonName")]
        public string PersonName{ get; set; }

        /// <summary>
        /// 需要修改的人员性别，1代表男性，2代表女性。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gender")]
        public long? Gender{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PersonId", this.PersonId);
            this.SetParamSimple(map, prefix + "PersonName", this.PersonName);
            this.SetParamSimple(map, prefix + "Gender", this.Gender);
        }
    }
}

