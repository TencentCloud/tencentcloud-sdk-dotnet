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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class DescribeTaskResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务唯一ID，仅支持30天内的任务
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 上一次请求响应返回的分页信息。第一次可以不带，从头开始返回数据，每次返回MaxResults字段设置的数据量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextToken")]
        public string NextToken{ get; set; }

        /// <summary>
        /// 返回结果的最大行数，范围0~1000，默认为1000.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxResults")]
        public long? MaxResults{ get; set; }

        /// <summary>
        /// 是否转化数据类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTransformDataType")]
        public bool? IsTransformDataType{ get; set; }

        /// <summary>
        /// 返回结果集中字段长度截取，如果字段值长度超过该长度则截取到该长度
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataFieldCutLen")]
        public long? DataFieldCutLen{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "NextToken", this.NextToken);
            this.SetParamSimple(map, prefix + "MaxResults", this.MaxResults);
            this.SetParamSimple(map, prefix + "IsTransformDataType", this.IsTransformDataType);
            this.SetParamSimple(map, prefix + "DataFieldCutLen", this.DataFieldCutLen);
        }
    }
}

