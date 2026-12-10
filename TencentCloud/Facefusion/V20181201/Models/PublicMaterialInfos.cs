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

namespace TencentCloud.Facefusion.V20181201.Models
{
    using System.Collections.Generic;

    public class PublicMaterialInfos : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 素材Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialId")]
        public string MaterialId{ get; set; }

        /// <summary>
        /// 素材状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialStatus")]
        public long? MaterialStatus{ get; set; }

        /// <summary>
        /// 脸型参数P图
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlendParamPtu")]
        public long? BlendParamPtu{ get; set; }

        /// <summary>
        /// 五官参数P图
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PositionParamPtu")]
        public long? PositionParamPtu{ get; set; }

        /// <summary>
        /// 脸型参数优图
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlendParamYoutu")]
        public long? BlendParamYoutu{ get; set; }

        /// <summary>
        /// 五官参数优图
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PositionParamYoutu")]
        public long? PositionParamYoutu{ get; set; }

        /// <summary>
        /// 素材COS地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// 人脸信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaterialFaceList")]
        public MaterialFaceList[] MaterialFaceList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MaterialId", this.MaterialId);
            this.SetParamSimple(map, prefix + "MaterialStatus", this.MaterialStatus);
            this.SetParamSimple(map, prefix + "BlendParamPtu", this.BlendParamPtu);
            this.SetParamSimple(map, prefix + "PositionParamPtu", this.PositionParamPtu);
            this.SetParamSimple(map, prefix + "BlendParamYoutu", this.BlendParamYoutu);
            this.SetParamSimple(map, prefix + "PositionParamYoutu", this.PositionParamYoutu);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamArrayObj(map, prefix + "MaterialFaceList.", this.MaterialFaceList);
        }
    }
}

