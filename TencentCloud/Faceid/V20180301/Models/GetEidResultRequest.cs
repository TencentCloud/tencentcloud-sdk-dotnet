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

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class GetEidResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// E证通流程的唯一标识，调用[GetEidToken](https://cloud.tencent.com/document/product/1007/54089)接口时生成。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EidToken")]
        public string EidToken{ get; set; }

        /// <summary>
        /// 指定需要拉取的结果信息。
        /// - 取值范围：
        ///      0：全部。
        ///     1：文本类。
        ///     2：身份证信息。
        ///     3：最佳截图信息。
        ///     5：意愿核身朗读模式相关结果。
        ///     6：意愿核身问答/点头模式相关结果。
        /// - 例如 13表示拉取文本类、最佳截图信息。
        /// - 默认值：0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InfoType")]
        public string InfoType{ get; set; }

        /// <summary>
        /// 从活体视频中截取一定张数的最佳帧。
        /// - 默认为0，最大为3，超出3的最多只给3张。
        /// - InfoType需要包含3。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BestFramesCount")]
        public ulong? BestFramesCount{ get; set; }

        /// <summary>
        /// 是否对身份证照片进行裁边。
        /// - 默认为false。
        /// - InfoType需要包含2。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCutIdCardImage")]
        public bool? IsCutIdCardImage{ get; set; }

        /// <summary>
        /// 是否需要从身份证中抠出头像。
        /// - 默认为false。
        /// - InfoType需要包含2。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNeedIdCardAvatar")]
        public bool? IsNeedIdCardAvatar{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EidToken", this.EidToken);
            this.SetParamSimple(map, prefix + "InfoType", this.InfoType);
            this.SetParamSimple(map, prefix + "BestFramesCount", this.BestFramesCount);
            this.SetParamSimple(map, prefix + "IsCutIdCardImage", this.IsCutIdCardImage);
            this.SetParamSimple(map, prefix + "IsNeedIdCardAvatar", this.IsNeedIdCardAvatar);
        }
    }
}

