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

namespace TencentCloud.Cdwch.V20200915.Models
{
    using System.Collections.Generic;

    public class DescribeBackUpScheduleResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 备份是否开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackUpOpened")]
        public bool? BackUpOpened{ get; set; }

        /// <summary>
        /// 元数据备份策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaStrategy")]
        public ScheduleStrategy MetaStrategy{ get; set; }

        /// <summary>
        /// 表数据备份策略
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataStrategy")]
        public ScheduleStrategy DataStrategy{ get; set; }

        /// <summary>
        /// 备份表列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackUpContents")]
        public BackupTableContent[] BackUpContents{ get; set; }

        /// <summary>
        /// 备份的状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackUpStatus")]
        public long? BackUpStatus{ get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMsg")]
        public string ErrorMsg{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackUpOpened", this.BackUpOpened);
            this.SetParamObj(map, prefix + "MetaStrategy.", this.MetaStrategy);
            this.SetParamObj(map, prefix + "DataStrategy.", this.DataStrategy);
            this.SetParamArrayObj(map, prefix + "BackUpContents.", this.BackUpContents);
            this.SetParamSimple(map, prefix + "BackUpStatus", this.BackUpStatus);
            this.SetParamSimple(map, prefix + "ErrorMsg", this.ErrorMsg);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

